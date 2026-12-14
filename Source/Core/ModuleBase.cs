extern alias Silksong;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using UnityEngine;
using Log = HornetInHallownest.Util.Log;

namespace HornetInHallownest.Core;

public abstract class ModuleBase {
    private const BindingFlags AllMethods =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    internal static MonoBehaviour Runtime = null!;

    private readonly List<IDisposable> disposables = [];

    // HK's hit-stop (FreezeMoment, such as a hit on armor) stops time too, but HK never pauses during one.
    internal static bool Paused =>
        Time.timeScale == 0f && !(GameManager.instance && GameManager.instance.TimeSlowed);

    // Pass as Detour's paramTypes to hook the parameterless overload of an overloaded method.
    protected static readonly Type[] NoParams = new Type[0];

    public abstract string Id { get; }

    // Whether HornetActiveUpdate should run while the game is paused
    public virtual bool RunWhilePaused => false;

    public abstract void Initialize();

    // Per-frame hook, called only while Hornet is the active hero.
    public virtual void HornetActiveUpdate(Silksong::HeroController hero) { }

    // Called when switching between hornet and knight
    public virtual void HornetToggled(bool active) { }

    public void Deinitialize() {
        OnDeinitialize();
        for (var i = disposables.Count - 1; i >= 0; i--)
            try {
                disposables[i].Dispose();
            } catch (Exception e) {
                Log.Error($"[{Id}] dispose: {e}");
            }

        disposables.Clear();
    }

    protected virtual void OnDeinitialize() { }

    protected T Track<T>(T disposable) where T : IDisposable {
        disposables.Add(disposable);
        return disposable;
    }

    protected Coroutine StartCoroutine(IEnumerator routine) {
        return Runtime.StartCoroutine(routine);
    }

    protected void LogInfo(object? msg) => Log.Info($"[{Id}] {msg}");

    protected void LogDebug(object? msg) => Log.Debug($"[{Id}] {msg}");

    protected void LogError(object? msg) => Log.Error($"[{Id}] {msg}");

    protected void LogInfoOnce(string key, object? msg) => Log.InfoOnce(key, $"[{Id}] {msg}");

    protected void LogDebugOnce(string key, object? msg) => Log.DebugOnce(key, $"[{Id}] {msg}");

    protected void LogErrorOnce(string key, object? msg) => Log.ErrorOnce(key, $"[{Id}] {msg}");

    protected Hook Detour<TDelegate>(Type type, string method, TDelegate hook, params Type[] paramTypes)
        where TDelegate : Delegate =>
        Track(new Hook(FindMethod(type, method, paramTypes), hook));

    protected ILHook ILHook(Type type, string method, ILContext.Manipulator manipulator, params Type[] paramTypes) =>
        Track(new ILHook(FindMethod(type, method, paramTypes), manipulator));

    protected ILHook RewriteParameter<TSelf, TParam>(string method, string param, Func<TSelf, TParam, TParam> rewrite) =>
        ILHook(typeof(TSelf), method, il => {
            var arg = il.Method.Parameters.Single(p => p.Name == param);
            var c = new ILCursor(il);
            c.Emit(OpCodes.Ldarg_0);
            c.Emit(OpCodes.Ldarg, arg);
            c.EmitDelegate(rewrite);
            c.Emit(OpCodes.Starg, arg);
        });

    private static MethodInfo FindMethod(Type type, string method, Type[] paramTypes) {
        // An empty params array means "the only method with this name"; NoParams is told apart by reference.
        var mi = paramTypes.Length > 0 || ReferenceEquals(paramTypes, NoParams)
            ? type.GetMethod(method, AllMethods, null, paramTypes, null)
            : type.GetMethod(method, AllMethods);
        return mi ?? throw new MissingMethodException(type.FullName, method);
    }
}
