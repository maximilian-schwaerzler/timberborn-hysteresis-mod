using Bindito.Core;
using Timberborn.AutomationBuildings;
using Timberborn.EntityPanelSystem;
using Timberborn.TemplateInstantiation;

namespace HysteresisMod {
  [Context("Game")]
  public class HysteresisConfigurator : Configurator {

    protected override void Configure() {
      Bind<HysteresisDepthSensor>().AsTransient();
      Bind<HysteresisDepthSensorMarker>().AsTransient();
      Bind<HysteresisDepthSensorFragment>().AsSingleton();
      MultiBind<TemplateModule>().ToProvider(ProvideTemplateModule).AsSingleton();
      MultiBind<EntityPanelModule>().ToProvider<EntityPanelModuleProvider>().AsSingleton();
    }

    private static TemplateModule ProvideTemplateModule() {
      var builder = new TemplateModule.Builder();
      builder.AddDecorator<DepthSensor, HysteresisDepthSensor>();
      builder.AddDecorator<DepthSensor, HysteresisDepthSensorMarker>();
      return builder.Build();
    }

    private class EntityPanelModuleProvider : IProvider<EntityPanelModule> {

      private readonly HysteresisDepthSensorFragment _fragment;

      public EntityPanelModuleProvider(HysteresisDepthSensorFragment fragment) {
        _fragment = fragment;
      }

      public EntityPanelModule Get() {
        var builder = new EntityPanelModule.Builder();
        builder.AddTopFragment(_fragment);
        return builder.Build();
      }

    }

  }
}
