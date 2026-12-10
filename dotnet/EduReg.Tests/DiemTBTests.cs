using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests;

[TestFixture]
public class DiemTBTests
{
    [Test]
    public void TinhDiemTB_VongLap0PhanTu_TraVe0()
    {
        // Arrange
        double[] diem = Array.Empty<double>();
        int[] tinChi = Array.Empty<int>();

        // Act
        double thucTe = DiemTB.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(0.0).Within(1e-9));
    }

    [Test]
    public void TinhDiemTB_VongLap1PhanTu_TraVeChinhNo()
    {
        // Arrange
        double[] diem = { 8.5 };
        int[] tinChi = { 3 };

        // Act
        double thucTe = DiemTB.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(8.5).Within(1e-9));
    }

    [Test]
    public void TinhDiemTB_VongLap2PhanTu_TinhDungTrongSo()
    {
        // Arrange: (8.0*3 + 9.0*2) / (3+2) = 42 / 5 = 8.4
        double[] diem = { 8.0, 9.0 };
        int[] tinChi = { 3, 2 };

        // Act
        double thucTe = DiemTB.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(8.4).Within(1e-9));
    }

    [Test]
    public void TinhDiemTB_VongLapNhieuPhanTu_LamTron2ChuSo()
    {
        // Arrange: (7.5*3 + 8.0*4 + 9.0*3 + 6.5*2 + 8.5*3) / 15 = 120.0 / 15 = 8.0;
        // Dùng bộ có phần thập phân dài: (8.0*3 + 7.0*2 + 9.0*2) / 7 = 56/7 = 8.0;
        // Bộ 5 phần tử: (7.2*3 + 8.4*2 + 6.8*3 + 9.1*4 + 7.5*1) / 13 = 102.7 / 13 = 7.9
        // Bộ lẻ: (8.0*2 + 7.5*3 + 9.2*3 + 6.7*2 + 8.3*1) / 11 = 87.8 / 11 = 7.981818... -> 7.98
        double[] diem = { 8.0, 7.5, 9.2, 6.7, 8.3 };
        int[] tinChi = { 2, 3, 3, 2, 1 };

        // Act
        double thucTe = DiemTB.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(7.98).Within(1e-9));
    }

    [Test]
    public void TinhDiemTB_HaiMangKhacDoDai_NemArgumentException()
    {
        // Arrange
        double[] diem = { 8.0, 7.5, 9.0 };
        int[] tinChi = { 3, 2 };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => DiemTB.TinhDiemTB(diem, tinChi));
    }
}
