using CoreVigil.Core.Models;

namespace CoreVigil.Tests.Monitoring
{
    public sealed class MemorySnapshotTests
    {
        [Fact]
        public void CommittedBytes_ConLimiteYDisponibilidad_CalculaLaDiferencia()
        {
            var snapshot = new MemorySnapshot
            {
                CommitLimitBytes = 8UL * 1024 * 1024 * 1024,
                AvailableCommitBytes = 2UL * 1024 * 1024 * 1024
            };

            Assert.Equal(
                6UL * 1024 * 1024 * 1024,
                snapshot.CommittedBytes);
        }

        [Fact]
        public void CommittedBytes_DisponibilidadMayorQueLimite_DevuelveCero()
        {
            var snapshot = new MemorySnapshot
            {
                CommitLimitBytes = 1024,
                AvailableCommitBytes = 2048
            };

            Assert.Equal(0UL, snapshot.CommittedBytes);
        }

        [Fact]
        public void AvailableGigabytes_ConvierteBytesABase1024()
        {
            var snapshot = new MemorySnapshot
            {
                AvailableBytes = 3UL * 1024 * 1024 * 1024
            };

            Assert.Equal(3.0, snapshot.AvailableGigabytes);
        }

        [Fact]
        public void PhysicalUsedBytes_AvailabilityMayorQueTotal_DevuelveCero()
        {
            var snapshot = new MemorySnapshot
            {
                TotalBytes = 1024,
                AvailableBytes = 2048
            };

            Assert.Equal(0UL, snapshot.UsedBytes);
        }
    }
}
