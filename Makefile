ifndef SILKSONG_VERSION
SILKSONG_VERSION := $(shell dotnet msbuild $(CURDIR)/Source/HornetInHallownest.csproj -getProperty:SilksongVersion)
endif
SILKSONG_MANAGED_ARG := $(if $(SILKSONG_MANAGED),"-p:SilksongManaged=$(SILKSONG_MANAGED)")

LOCAL_REFS := $(CURDIR)/local-refs/$(SILKSONG_VERSION)
CI_REFS := $(CURDIR)/ci-refs/$(SILKSONG_VERSION)

# assembly-publicizer targets .NET 6
export DOTNET_ROLL_FORWARD := Major

.PHONY: local-refs ci-refs docs help

help:
	@echo "HornetInHallownest asset pipeline:"
	@echo "  make local-refs        prefix dlls with Silksong into local-refs/<SILKSONG_VERSION>/<tf>/Silksong.*.dll (downgraded for hk1578), publicized"
	@echo "  make ci-refs           Stub local-refs into ci-refs"
	@echo "  make docs              regenerate tag docs"

TAGS_JQ := .layers | to_entries[] | (.key|tostring) + " " + .value

docs: docs/tags-hk.txt docs/tags-hkss.txt

docs/tags-hk.txt:
	rabex --steam-game 'Hollow Knight' file globalgamemanagers object TagManager cat --jq '$(TAGS_JQ)' | sed 's/^"//;s/"$$//' > $@

docs/tags-hkss.txt:
	rabex --steam-game 'Silksong'      file globalgamemanagers object TagManager cat --jq '$(TAGS_JQ)' | sed 's/^"//;s/"$$//' > $@

local-refs:
	dotnet msbuild $(CURDIR)/Source/HornetInHallownest.csproj -t:GenerateLocalRefs -p:TargetFramework=hk1512620 -p:SilksongVersion=$(SILKSONG_VERSION) $(SILKSONG_MANAGED_ARG)
	dotnet msbuild $(CURDIR)/Source/HornetInHallownest.csproj -t:GenerateLocalRefs -p:TargetFramework=hk1578 -p:SilksongVersion=$(SILKSONG_VERSION) $(SILKSONG_MANAGED_ARG)
	assembly-publicizer -f -o $(LOCAL_REFS)/hk1512620 $(LOCAL_REFS)/hk1512620/Silksong.*.dll
	assembly-publicizer -f -o $(LOCAL_REFS)/hk1578 $(LOCAL_REFS)/hk1578/Silksong.*.dll

# Stub the references into ci-refs
ci-refs: local-refs
	rm -rf $(CI_REFS)
	mkdir -p $(CI_REFS)/hk1512620 $(CI_REFS)/hk1578
	refasmer --all -O $(CI_REFS)/hk1512620 $(LOCAL_REFS)/hk1512620/Silksong.*.dll
	refasmer --all -O $(CI_REFS)/hk1578 $(LOCAL_REFS)/hk1578/Silksong.*.dll \
	  $(addprefix $(LOCAL_REFS)/hk1578/,Unity.Addressables.dll Unity.ResourceManager.dll Newtonsoft.Json.UnityConverters.dll)
