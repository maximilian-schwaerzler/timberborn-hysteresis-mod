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
      Bind<HysteresisContaminationSensor>().AsTransient();
      Bind<HysteresisFlowSensor>().AsTransient();
      Bind<HysteresisPowerMeter>().AsTransient();
      Bind<HysteresisResourceCounter>().AsTransient();
      Bind<HysteresisPopulationCounter>().AsTransient();
      Bind<HysteresisScienceCounter>().AsTransient();
      Bind<HysteresisDepthSensorFragment>().AsSingleton();
      Bind<HysteresisContaminationSensorFragment>().AsSingleton();
      Bind<HysteresisFlowSensorFragment>().AsSingleton();
      Bind<HysteresisPowerMeterFragment>().AsSingleton();
      Bind<HysteresisResourceCounterFragment>().AsSingleton();
      Bind<HysteresisPopulationCounterFragment>().AsSingleton();
      Bind<HysteresisScienceCounterFragment>().AsSingleton();
      MultiBind<TemplateModule>().ToProvider(ProvideTemplateModule).AsSingleton();
      MultiBind<EntityPanelModule>().ToProvider<EntityPanelModuleProvider>().AsSingleton();
    }

    private static TemplateModule ProvideTemplateModule() {
      var builder = new TemplateModule.Builder();
      builder.AddDecorator<DepthSensor, HysteresisDepthSensor>();
      builder.AddDecorator<DepthSensor, HysteresisDepthSensorMarker>();
      builder.AddDecorator<ContaminationSensor, HysteresisContaminationSensor>();
      builder.AddDecorator<FlowSensor, HysteresisFlowSensor>();
      builder.AddDecorator<PowerMeter, HysteresisPowerMeter>();
      builder.AddDecorator<ResourceCounter, HysteresisResourceCounter>();
      builder.AddDecorator<PopulationCounter, HysteresisPopulationCounter>();
      builder.AddDecorator<ScienceCounter, HysteresisScienceCounter>();
      return builder.Build();
    }

    private class EntityPanelModuleProvider : IProvider<EntityPanelModule> {

      private readonly HysteresisDepthSensorFragment _depthSensor;
      private readonly HysteresisContaminationSensorFragment _contaminationSensor;
      private readonly HysteresisFlowSensorFragment _flowSensor;
      private readonly HysteresisPowerMeterFragment _powerMeter;
      private readonly HysteresisResourceCounterFragment _resourceCounter;
      private readonly HysteresisPopulationCounterFragment _populationCounter;
      private readonly HysteresisScienceCounterFragment _scienceCounter;

      public EntityPanelModuleProvider(HysteresisDepthSensorFragment depthSensor,
                                       HysteresisContaminationSensorFragment contaminationSensor,
                                       HysteresisFlowSensorFragment flowSensor,
                                       HysteresisPowerMeterFragment powerMeter,
                                       HysteresisResourceCounterFragment resourceCounter,
                                       HysteresisPopulationCounterFragment populationCounter,
                                       HysteresisScienceCounterFragment scienceCounter) {
        _depthSensor = depthSensor;
        _contaminationSensor = contaminationSensor;
        _flowSensor = flowSensor;
        _powerMeter = powerMeter;
        _resourceCounter = resourceCounter;
        _populationCounter = populationCounter;
        _scienceCounter = scienceCounter;
      }

      public EntityPanelModule Get() {
        var builder = new EntityPanelModule.Builder();
        // Same panel section as the vanilla fragment, so the band sits next to it.
        builder.AddTopFragment(_depthSensor);
        builder.AddTopFragment(_contaminationSensor);
        builder.AddTopFragment(_flowSensor);
        builder.AddMiddleFragment(_powerMeter);
        builder.AddMiddleFragment(_resourceCounter);
        builder.AddMiddleFragment(_populationCounter);
        builder.AddMiddleFragment(_scienceCounter);
        return builder.Build();
      }

    }

  }
}
