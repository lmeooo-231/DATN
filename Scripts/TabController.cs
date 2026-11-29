using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    public Image[] tabImage;
    public GameObject[] pages;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActivateTab(0);
    }
    public void ActivateTab(int tabNo)
    {
        // BƯỚC 1: Duyệt qua toàn bộ danh sách để ẨN tất cả các trang cũ đi
        for (int i = 0; i < pages.Length; i++)
        {
            tabImage[i].color = Color.grey; // Đổi nút thành màu tối (Chưa chọn)
            pages[i].SetActive(false);     // Ẩn trang nội dung đi
        }

        // BƯỚC 2: (Đã đưa ra ngoài vòng lặp for) CHỈ BẬT DUY NHẤT trang được người chơi click chọn
        if (tabNo >= 0 && tabNo < pages.Length)
        {
            tabImage[tabNo].color = Color.white; // Đổi nút thành màu sáng (Đang chọn)
            pages[tabNo].SetActive(true);        // Hiện trang nội dung lên
        }
    }
    
}
