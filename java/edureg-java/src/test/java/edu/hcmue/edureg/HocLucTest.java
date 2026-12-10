package edu.hcmue.edureg;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.CsvSource;

import static org.junit.jupiter.api.Assertions.assertEquals;

@DisplayName("Bài 9.3 – Xếp loại học lực theo thang điểm 4 (BVA)")
class HocLucTest {

    @ParameterizedTest(name = "[{index}] Điểm TB4 = {0} → {1}")
    @CsvSource({
        // Giá trị không hợp lệ ngoài biên [0, 4]
        "-0.01, Không hợp lệ",
        "-1.0,  Không hợp lệ",
        "4.01,  Không hợp lệ",
        "5.0,   Không hợp lệ",

        // Biên 0 và biên 2.0 (Yếu: [0.0, 2.0))
        "0.0,   Yếu",
        "0.01,  Yếu",
        "1.99,  Yếu",

        // Biên 2.0 và 2.5 (Trung bình: [2.0, 2.5))
        "2.0,   Trung bình",
        "2.01,  Trung bình",
        "2.49,  Trung bình",

        // Biên 2.5 và 3.2 (Khá: [2.5, 3.2))
        "2.5,   Khá",
        "2.51,  Khá",
        "3.19,  Khá",

        // Biên 3.2 và 3.6 (Giỏi: [3.2, 3.6))
        "3.2,   Giỏi",
        "3.21,  Giỏi",
        "3.59,  Giỏi",

        // Biên 3.6 và 4.0 (Xuất sắc: [3.6, 4.0])
        "3.6,   Xuất sắc",
        "3.61,  Xuất sắc",
        "3.99,  Xuất sắc",
        "4.0,   Xuất sắc"
    })
    void xepLoaiHocLuc_GiaTriBienVaKhongHopLe(double diemTB4, String mongDoi) {
        // Arrange & Act
        String thucTe = HocLuc.xepLoaiHocLuc(diemTB4);

        // Assert
        assertEquals(mongDoi, thucTe);
    }
}
