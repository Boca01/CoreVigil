using System.Diagnostics;
using System.Runtime.InteropServices;

namespace CoreVigil.Monitoring
{
    public sealed class PagingActivityMonitor : IDisposable
    {
        private const uint ErrorSuccess = 0;
        private const uint PdhCStatusValidData = 0;
        private const uint PdhCStatusNewData = 1;
        private const uint PdhFormatDouble = 0x00000200;
        private const string PagesInputCounterPath =
            @"\Memory\Pages Input/sec";

        private IntPtr _queryHandle;
        private IntPtr _counterHandle;
        private bool _hasInitialSample;
        private bool _disposed;

        public PagingActivityMonitor()
        {
            try
            {
                uint status = PdhOpenQuery(
                    null,
                    IntPtr.Zero,
                    out _queryHandle);

                if (status != ErrorSuccess)
                {
                    DisableCounter(
                        $"No fue posible abrir la consulta PDH. Código: 0x{status:X8}.");
                    return;
                }

                status = PdhAddEnglishCounter(
                    _queryHandle,
                    PagesInputCounterPath,
                    IntPtr.Zero,
                    out _counterHandle);

                if (status != ErrorSuccess)
                {
                    DisableCounter(
                        $"No fue posible agregar el contador de páginas. Código: 0x{status:X8}.");
                }
            }
            catch (Exception ex)
            {
                DisableCounter(
                    $"No fue posible inicializar el contador de páginas: {ex}");
            }
        }

        public double? GetPagesInputPerSecond()
        {
            if (_disposed ||
                _queryHandle == IntPtr.Zero ||
                _counterHandle == IntPtr.Zero)
            {
                return null;
            }

            try
            {
                uint status = PdhCollectQueryData(
                    _queryHandle);

                if (status != ErrorSuccess)
                {
                    DisableCounter(
                        $"No fue posible recopilar el contador de páginas. Código: 0x{status:X8}.");
                    return null;
                }

                if (!_hasInitialSample)
                {
                    _hasInitialSample = true;
                    return null;
                }

                status = PdhGetFormattedCounterValue(
                    _counterHandle,
                    PdhFormatDouble,
                    out _,
                    out PDH_FMT_COUNTERVALUE value);

                if (status != ErrorSuccess)
                {
                    DisableCounter(
                        $"No fue posible leer el contador de páginas. Código: 0x{status:X8}.");
                    return null;
                }

                return ValidateCounterValue(
                    value.CStatus,
                    value.DoubleValue);
            }
            catch (Exception ex)
            {
                DisableCounter(
                    $"Falló la lectura del contador de páginas: {ex}");
                return null;
            }
        }

        internal static double? ValidateCounterValue(
            uint counterStatus,
            double value)
        {
            if ((counterStatus != PdhCStatusValidData &&
                 counterStatus != PdhCStatusNewData) ||
                !double.IsFinite(value) ||
                value < 0.0)
            {
                return null;
            }

            return value;
        }

        private void DisableCounter(
            string message)
        {
            Debug.WriteLine(message);

            if (_queryHandle != IntPtr.Zero)
            {
                PdhCloseQuery(_queryHandle);
                _queryHandle = IntPtr.Zero;
                _counterHandle = IntPtr.Zero;
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            if (_queryHandle != IntPtr.Zero)
            {
                PdhCloseQuery(_queryHandle);
                _queryHandle = IntPtr.Zero;
                _counterHandle = IntPtr.Zero;
            }

            _disposed = true;
            GC.SuppressFinalize(this);
        }

        [DllImport(
            "pdh.dll",
            CharSet = CharSet.Unicode)]
        private static extern uint PdhOpenQuery(
            string? dataSource,
            IntPtr userData,
            out IntPtr query);

        [DllImport(
            "pdh.dll",
            CharSet = CharSet.Unicode,
            EntryPoint = "PdhAddEnglishCounterW")]
        private static extern uint PdhAddEnglishCounter(
            IntPtr query,
            string fullCounterPath,
            IntPtr userData,
            out IntPtr counter);

        [DllImport("pdh.dll")]
        private static extern uint PdhCollectQueryData(
            IntPtr query);

        [DllImport("pdh.dll")]
        private static extern uint PdhGetFormattedCounterValue(
            IntPtr counter,
            uint format,
            out uint counterType,
            out PDH_FMT_COUNTERVALUE value);

        [DllImport("pdh.dll")]
        private static extern uint PdhCloseQuery(
            IntPtr query);

        [StructLayout(LayoutKind.Sequential)]
        private struct PDH_FMT_COUNTERVALUE
        {
            public uint CStatus;
            public double DoubleValue;
        }
    }
}
