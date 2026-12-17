using CoreVigil.Monitoring;

namespace CoreVigil.Tests.Monitoring
{
    public sealed class PagingActivityMonitorTests
    {
        [Fact]
        public void ValidateCounterValue_EstadosValidos_ConservaLaLectura()
        {
            Assert.Equal(
                12.5,
                PagingActivityMonitor.ValidateCounterValue(
                    counterStatus: 0,
                    value: 12.5));

            Assert.Equal(
                0.0,
                PagingActivityMonitor.ValidateCounterValue(
                    counterStatus: 1,
                    value: 0.0));
        }

        [Fact]
        public void ValidateCounterValue_EstadoNoValido_DevuelveNull()
        {
            Assert.Null(
                PagingActivityMonitor.ValidateCounterValue(
                    counterStatus: 2,
                    value: 12.5));
        }

        [Fact]
        public void ValidateCounterValue_ValorNoFinitoONegativo_DevuelveNull()
        {
            Assert.Null(
                PagingActivityMonitor.ValidateCounterValue(
                    counterStatus: 0,
                    value: double.NaN));

            Assert.Null(
                PagingActivityMonitor.ValidateCounterValue(
                    counterStatus: 0,
                    value: double.PositiveInfinity));

            Assert.Null(
                PagingActivityMonitor.ValidateCounterValue(
                    counterStatus: 0,
                    value: -1.0));
        }
    }
}
