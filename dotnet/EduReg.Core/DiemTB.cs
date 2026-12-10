namespace EduReg.Core;

/// <summary>
/// Bài 9.4 – Tính điểm trung bình có trọng số theo tín chỉ, làm tròn 2 chữ số thập phân.
/// </summary>
public static class DiemTB
{
    public static double TinhDiemTB(double[] diem, int[] tinChi)
    {
        if (diem == null || tinChi == null)
        {
            throw new ArgumentNullException(diem == null ? nameof(diem) : nameof(tinChi));
        }

        if (diem.Length != tinChi.Length)
        {
            throw new ArgumentException("Hai mảng điểm và tín chỉ phải có cùng độ dài.");
        }

        if (diem.Length == 0)
        {
            return 0.0;
        }

        double tongTich = 0.0;
        int tongTinChi = 0;
        for (int i = 0; i < diem.Length; i++)
        {
            if (tinChi[i] <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tinChi), "Số tín chỉ phải dương.");
            }
            tongTich += diem[i] * tinChi[i];
            tongTinChi += tinChi[i];
        }

        return Math.Round(tongTich / tongTinChi, 2, MidpointRounding.AwayFromZero);
    }
}
