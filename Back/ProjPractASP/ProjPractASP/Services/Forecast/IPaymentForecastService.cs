using ProjPractASP.Model.ForecastModule;

namespace ProjPractASP.Services.Forecast
{
    public interface IPaymentForecastService
    {
        ForecastResult Calculate(ForecastRequestDto requestDto);
    }
}
