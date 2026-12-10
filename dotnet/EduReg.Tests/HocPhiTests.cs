using System.Globalization;
using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests;

[TestFixture]
public class HocPhiTests
{
    [TestCase(3, false, 'K', 1_500_000, TestName = "HP01_LyThuyet_KhongMienGiam")]
    [TestCase(3, true, 'K', 1_800_000, TestName = "HP02_ThucHanh_KhongMienGiam")]
    [TestCase(3, false, 'A', 0, TestName = "HP03_LyThuyet_DienA_Mien100")]
    [TestCase(4, true, 'A', 0, TestName = "HP04_ThucHanh_DienA_Mien100")]
    [TestCase(3, false, 'B', 750_000, TestName = "HP05_LyThuyet_DienB_Giam50")]
    [TestCase(3, true, 'B', 900_000, TestName = "HP06_ThucHanh_DienB_Giam50")]
    [TestCase(3, false, 'C', 1_050_000, TestName = "HP07_LyThuyet_DienC_Giam30")]
    [TestCase(3, true, 'C', 1_260_000, TestName = "HP08_ThucHanh_DienC_Giam30")]
    public void TinhHocPhi_HopLe_TraVeDungGiaTri(int soTinChi, bool thucHanh, char dien, decimal mongDoi)
    {
        // Act
        decimal thucTe = HocPhi.TinhHocPhi(soTinChi, thucHanh, dien);

        // Assert
        Assert.That(thucTe, Is.EqualTo(mongDoi));
    }

    [TestCase(0, false, 'K', TestName = "HP09_SoTinChiBang0_NemNgoaiLe")]
    [TestCase(-2, true, 'B', TestName = "HP10_SoTinChiAm_NemNgoaiLe")]
    public void TinhHocPhi_SoTinChiKhongDuong_NemNgoaiLe(int soTinChi, bool thucHanh, char dien)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => HocPhi.TinhHocPhi(soTinChi, thucHanh, dien));
    }

    public static IEnumerable<TestCaseData> DocDuLieuCsv()
    {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "hoc-phi.csv");
        int dong = 0;
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            dong++;
            string[] parts = line.Split(',');
            int soTinChi = int.Parse(parts[0], CultureInfo.InvariantCulture);
            bool thucHanh = bool.Parse(parts[1]);
            char dien = parts[2][0];
            decimal mongDoi = decimal.Parse(parts[3], CultureInfo.InvariantCulture);
            yield return new TestCaseData(soTinChi, thucHanh, dien, mongDoi)
                .SetName($"CSV_{dong:D2}_TC{soTinChi}_TH{thucHanh}_Dien{dien}");
        }
    }

    [TestCaseSource(nameof(DocDuLieuCsv))]
    public void TinhHocPhi_DuLieuTuCsv_KhopDacTaR06(int soTinChi, bool thucHanh, char dien, decimal mongDoi)
    {
        // Act
        decimal thucTe = HocPhi.TinhHocPhi(soTinChi, thucHanh, dien);

        // Assert
        Assert.That(thucTe, Is.EqualTo(mongDoi));
    }
}
