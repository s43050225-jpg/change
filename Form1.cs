namespace ChangeCalc
{
    public partial class Form1 : Form

    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            // 每次計算前先清空找零明細清單
            lstDetail.Items.Clear();
            // 每次計算前先重設顯示金額的 Label 文字
            lblChange.Text = "";
            // 宣告變數存放商品金額
            int price ;
            // 宣告變數存放客人付錢的金額
            int paid;

            // 用 int.TryParse 判斷兩個輸入是否都是整數，避免輸入非數字時當機
            if (!int.TryParse(txtPrice.Text, out price) || !int.TryParse(txtPaid.Text, out paid))
            {
                // 金額不足時顯示提醒資訊
                lblChange.Text = "請輸入數字";
            }
            else if (paid <0|| price <0)
            {
                lblChange.Text = "金額不能為負數";
            }
            else if (paid < price)
            {
                // 計算應補金額（商品金額減去付款金額）
                int shortage = price - paid;
                // 在 Label 顯示應補金額
                lblChange.Text = "應補：" + shortage + " 元";
            }
            else
            {
                // 計算找需要找多少金額
                int change = paid - price;
                // 在Label裡面顯示應找金額
                lblChange.Text = "應找：" + change + " 元";

                // 宣告面額陣列，由大到小排列
                int[] coins = { 1000,500,100,50,10,5,1 };

                // 用 for 迴圈檢查每種面額
                for (int i = 0; i < coins.Length; i++)
                {
                    // 用除法算出目前面額需要幾張或幾枚
                    int count = change / coins[i];
                    // 用餘數算出找完這個面額最後所剩下的金額
                    change = change % coins[i];

                    // 只把張數大於 0 的面額加入 ListBox
                    if (count > 0)
                    {
                        // 依「50 元 × 1」格式加入明細
                        lstDetail.Items.Add(coins[i] + " 元 × " + count);
                    }
                }
            }
        }
    }
}
