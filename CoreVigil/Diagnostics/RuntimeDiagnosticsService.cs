using System.Diagnostics;
using CoreVigil.Core.Models;

namespace CoreVigil.Diagnostics
{
    /// <summary>
    /// Obtiene métricas internas del proceso de CoreVigil
    /// para evaluar su impacto durante la ejecución.
    /// </summary>
    public sealed class RuntimeDiagnosticsService : IDisposable
    {
        private readonly Process _currentProcess;

        private TimeSpan _previousProcessorTime;
        private DateTime _previousTimestampUtc;
        private bool _hasPreviousSample;

        public RuntimeDiagnosticsService()
        {
            _currentProcess =
                Process.GetCurrentProcess();
        }

        public RuntimeSample Capture(
            TimeSpan applicationUptime,
            double systemCpuPercent,
            double cpuFrequencyMhz,
            double systemMemoryPercent,
            bool isHudVisible,
            bool isTopmost,
            string trayState,
            MemorySnapshot? memorySnapshot = null,
            double? systemPagesInputPerSecond = null)
        {
            _currentProcess.Refresh();

            DateTime timestampUtc =
                DateTime.UtcNow;

            TimeSpan processorTime =
                _currentProcess.TotalProcessorTime;

            double sampleIntervalMilliseconds =
                CalculateSampleInterval(
                    timestampUtc);

            double coreVigilCpuPercent =
                CalculateCpuUsage(
                    processorTime,
                    timestampUtc);

            long workingSetBytes =
                _currentProcess.WorkingSet64;

            long managedHeapBytes =
                GC.GetTotalMemory(
                    forceFullCollection: false);
               GCMemoryInfo gcMemoryInfo =
                GC.GetGCMemoryInfo();

            long gcHeapSizeBytes =
                gcMemoryInfo.HeapSizeBytes;

            long gcIndex =
                gcMemoryInfo.Index;

            bool isManagedHeapReadingValid =
                managedHeapBytes >= 0;

            return new RuntimeSample
            {
                Timestamp = DateTime.Now,
                ApplicationUptime = applicationUptime,

                SampleIntervalMilliseconds =
                     sampleIntervalMilliseconds,

                SystemCpuPercent =
                    systemCpuPercent,

                CpuFrequencyMhz =
                    cpuFrequencyMhz,

                SystemMemoryPercent =
                    systemMemoryPercent,

                SystemMemoryAvailableBytes =
                    memorySnapshot?.AvailableBytes,

                SystemMemoryTotalBytes =
                    memorySnapshot?.TotalBytes,

                SystemMemoryCommittedBytes =
                    memorySnapshot?.CommittedBytes,

                SystemMemoryCommitLimitBytes =
                    memorySnapshot?.CommitLimitBytes,

                SystemPagesInputPerSecond =
                    systemPagesInputPerSecond,

                CoreVigilCpuPercent =
                    coreVigilCpuPercent,

                WorkingSetBytes =
                     workingSetBytes,

                ManagedHeapBytes =
                     managedHeapBytes,

                GcHeapSizeBytes =
                     gcHeapSizeBytes,

                GcIndex =
                     gcIndex,

                IsManagedHeapReadingValid =
                     isManagedHeapReadingValid,

                IsHudVisible =
                     isHudVisible,


                IsTopmost =
                    isTopmost,

                TrayState =
                    trayState
            };
        }

        private double CalculateSampleInterval(
    DateTime currentTimestampUtc)
        {
            if (!_hasPreviousSample)
            {
                return 0.0;
            }

            return
                (currentTimestampUtc -
                 _previousTimestampUtc)
                .TotalMilliseconds;
        }

        private double CalculateCpuUsage(
            TimeSpan currentProcessorTime,
            DateTime currentTimestampUtc)
        {
            if (!_hasPreviousSample)
            {
                _previousProcessorTime =
                    currentProcessorTime;

                _previousTimestampUtc =
                    currentTimestampUtc;

                _hasPreviousSample = true;

                return 0.0;
            }

            double elapsedMilliseconds =
                (currentTimestampUtc -
                 _previousTimestampUtc)
                .TotalMilliseconds;

            double processorMilliseconds =
                (currentProcessorTime -
                 _previousProcessorTime)
                .TotalMilliseconds;

            _previousProcessorTime =
                currentProcessorTime;

            _previousTimestampUtc =
                currentTimestampUtc;

            if (elapsedMilliseconds <= 0.0)
            {
                return 0.0;
            }

            double usagePercent =
                processorMilliseconds /
                elapsedMilliseconds /
                Environment.ProcessorCount *
                100.0;

            return Math.Clamp(
                usagePercent,
                0.0,
                100.0);
        }

        public void Dispose()
        {
            _currentProcess.Dispose();
        }
    }
}