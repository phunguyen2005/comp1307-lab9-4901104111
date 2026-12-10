namespace EduReg.Core;

/// <summary>
/// Đặc tả R06 – Tính học phí theo số tín chỉ, học phần thực hành và diện miễn giảm.
/// Đơn giá: 500.000 đ/tín chỉ; thực hành phụ thu 20% (* 1.2m).
/// Diện A: miễn 100% (0m); Diện B: giảm 50% (* 0.5m); Diện C: giảm 30% (* 0.7m); Diện K (khác): không giảm.
/// </summary>
public static class HocPhi
{
    public const decimal DonGia = 500_000m;

    public static decimal TinhHocPhi(int soTinChi, bool thucHanh, char dien)
    {
        if (soTinChi <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(soTinChi), "Số tín chỉ phải dương.");
        }

        decimal hocPhi = soTinChi * DonGia;
        if (thucHanh)
        {
            hocPhi *= 1.2m;
        }

        if (dien == 'A')
        {
            hocPhi = 0m;
        }
        else if (dien == 'B')
        {
            hocPhi *= 0.5m;
        }
        else if (dien == 'C')
        {
            hocPhi *= 0.7m;
        }

        return hocPhi;
    }
}
