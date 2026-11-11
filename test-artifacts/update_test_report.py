from datetime import datetime
from docx import Document

source = r"C:\Users\Administrator\source\repos\BAO_CAO_DO_AN_QUAN_LY_BAO_TRI_THIET_BI_Chuong6_da_sua.docx"
output = r"C:\Users\Administrator\source\repos\QuanLyBaoTri_UNETI3_TI17A1CL\BAO_CAO_DO_AN_QUAN_LY_BAO_TRI_THIET_BI_Chuong6_da_kiem_tra_testcase.docx"
doc = Document(source)
replacements = {
    "Các ca kiểm thử được xây dựng theo mục 22 của đề tài 41, đối chiếu yêu cầu và chạy trên bản sao database kiểm thử được khôi phục từ backup. Dự án build thành công với 0 lỗi (còn cảnh báo nullable). Lần chạy đầy đủ trước sửa ghi nhận 72 đạt và 6 chưa đạt. Sau khi sửa code, đã chạy lại cả 6 ca chưa đạt trên bản build mới; cả 6 đều đạt. Kết quả tổng hợp hiện tại: 78 đạt, 0 chưa đạt, 0 chưa kiểm thử. Database chính không bị thay đổi. Cột “Kết quả thực tế” dùng đúng “Đạt/Chưa đạt”; cột “Trạng thái” dùng đúng “Đã kiểm thử/Chưa kiểm thử”.":
    "Ngày 12/11/2026 đã chạy lại toàn bộ 78 test case trên ứng dụng tại cổng 5105, kết nối database kiểm thử QuanLyBaoTri_FullRegression: đăng nhập 7, phân quyền 12, CRUD 15, nghiệp vụ 24, dữ liệu không hợp lệ 12 và ngoại lệ 8. Kết quả: 78 đạt, 0 chưa đạt, 0 chưa kiểm thử. Các ca ghi dữ liệu được đối chiếu với trạng thái trong database. Tài khoản, loại thiết bị và thiết bị tạo tạm đã được dọn; một số trạng thái yêu cầu/lịch/kết quả được giữ lại trong database kiểm thử làm bằng chứng cho các luồng đã chạy. Database chính không bị thay đổi. Các ca được thực hiện thủ công qua HTTP; dự án chưa có project kiểm thử tự động.",
    "Tổng số test case đã thiết kế là 78 (đăng nhập 7, phân quyền 12, CRUD 15, nghiệp vụ 24, dữ liệu không hợp lệ 12, ngoại lệ 8). Lần chạy đầy đủ trước sửa code: 72 đạt, 6 chưa đạt. Sau khi sửa code, chạy lại sáu ca chưa đạt và cả sáu đều đạt; kết quả tổng hợp hiện tại: 78 đạt, 0 chưa đạt, 0 chưa kiểm thử. Bằng chứng retest: PQ-09 trả HTTP 403; CR-08 trả HTTP 200 với báo lỗi số seri trùng và database giữ SN-0002; CR-10 trả HTTP 302 và hồ sơ mới được lưu trong database; CR-13 trả HTTP 200 với thông báo không tìm thấy thiết bị phù hợp; NV-06 trả GET 200/POST 302 và yêu cầu 21 chuyển sang Đã hủy; NL-05 trả HTTP 400 với thông báo tài khoản kỹ thuật viên chưa liên kết hồ sơ.":
    "Tổng số test case trong các Bảng 37–42 là 78 (đăng nhập 7, phân quyền 12, CRUD 15, nghiệp vụ 24, dữ liệu không hợp lệ 12, ngoại lệ 8). Lần kiểm tra lại ngày 12/11/2026: 78 đạt, 0 chưa đạt, 0 chưa kiểm thử. Bằng chứng tiêu biểu: PQ-09 trả HTTP 403; CR-08 hiển thị lỗi seri trùng khi sửa; NV-10 gửi đồng thời hai POST nhưng chỉ lưu một lần xét; NV-13 từ chối lịch thứ hai do trùng thiết bị; NV-14 bật cảnh báo tại tải 5/5; NV-15 ghi tổng chi phí 150.000 đồng và hoàn tất yêu cầu/lịch; NV-17 đưa chi phí về 0 và NV-18 xác nhận thiết bị ngừng sử dụng; NV-20 hiển thị thiết bị có 3/3 lần sửa trong 12 tháng; NV-21 có tổng 31 thiết bị và 48 yêu cầu, khớp database; NL-08 làm mất Session cũ sau khi khởi động lại ứng dụng. Các ca còn lại đều có kết quả thực tế “Đạt” trong bảng tương ứng.",
    "Rủi ro cần kiểm thử trước: PQ-06, PQ-07, PQ-12 (thiếu phân quyền ở một số action ghi), CR-08 (trùng seri khi sửa), NV-06 (chênh lệch với đề bài về hủy yêu cầu).":
    "Các ca rủi ro cao đã được chạy lại: PQ-06, PQ-07 và PQ-12 bị từ chối khi gọi action ghi trái quyền; CR-08 báo seri trùng và không lưu; NV-06 cho phép hủy yêu cầu đã tiếp nhận khi chưa có lịch.",
    "8. Chưa có kiểm thử tự động, chưa thực hiện kiểm thử thủ công đầy đủ; Session lưu in-memory.":
    "8. Chưa có project kiểm thử tự động (xUnit/MSTest); 78 test case thủ công đã được chạy lại trên database kiểm thử. Session lưu in-memory nên phiên đăng nhập mất sau khi khởi động lại ứng dụng.",
    "2. Chạy toàn bộ test case ở Chương 6, điền “Kết quả thực tế” và “Trạng thái”.":
    "2. Đã chạy lại 78 test case ở Chương 6; kết quả được cập nhật trong các bảng. Nếu sửa mã nguồn trước khi nộp, cần chạy lại các ca liên quan và cập nhật kết quả."
}

def replace_paragraph(paragraph, new_text):
    if paragraph.runs:
        paragraph.runs[0].text = new_text
        for run in paragraph.runs[1:]:
            run.text = ""
    else:
        paragraph.add_run(new_text)

found = set()
for paragraph in doc.paragraphs:
    old = paragraph.text
    if old in replacements:
        replace_paragraph(paragraph, replacements[old])
        found.add(old)
missing = set(replacements) - found
if missing:
    raise RuntimeError(f"Missing expected paragraphs: {len(missing)}")
doc.core_properties.modified = datetime.now()
doc.save(output)
print(f"Saved {output}; updated {len(found)} paragraphs")
