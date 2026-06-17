using ClsTourismDatabussnis;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TourismManagementSystem
{
    public partial class FrmFirstLogin : Form
    {
        public FrmFirstLogin()
        {
            InitializeComponent();
        }
   

        private void FrmLogin_Paint(object sender, PaintEventArgs e)
        {



            // هترسمي المستطيل في المكان اللي فيه شاشة الكمبيوتر بالظبط
            Graphics g = e.Graphics;
            Brush blueBrush = new SolidBrush(Color.FromArgb(100, 93, 160, 221)); // لون أزرق مع شفافية

            // Rectangle(x, y, width, height)
            // غيري الأرقام دي لحد ما تظبط على مقاس الشاشة في الصورة
            g.FillRectangle(blueBrush, new Rectangle(50, 50, 100, 80));
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      
        private bool RegisterUser(string fullName, string username, string email, string password)
        {
            // الأفضل يكون PasswordHash (مش plain text)
            // INSERT INTO Users ...

            return true;
        }
        // Check if username exists 
        //private bool UserExists(string username)
        //{
        //    // هنا بننادي ميثود البزنس اللي بتاخد بارامتر واحد
        //    // وبنخزن النتيجة في كائن من نوع الكلاس مش DataTable
        //    ClsUserBussnuss user = ClsUserBussnuss.isUserExist(username);

        //    // لو الكائن مش null معناها المستخدم موجود
        //    return (user != null);
        //}
        private void ButtonRegister_Click(object sender, EventArgs e)
        {
            // التحقق من أن الحقول ليست فارغة قبل أي شيء
            if (string.IsNullOrWhiteSpace(TextBoxUserName.Text) || string.IsNullOrWhiteSpace(TextBoxPassword.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. نعمل object من كلاس البزنس (الآن الـ Constructor الفاضي متاح وشغال)
                ClsUserBussnuss user = new ClsUserBussnuss();

                // 2. نحط البيانات من الفورم للـ Object
                user.FullName = TextBoxFullName.Text;
                user.UserName = TextBoxUserName.Text;
                user.Email = TextBoxEmail.Text;
                user.Password = TextBoxPassword.Text; // طبقة الداتا والـ DTO سيتعاملان مع الهاش

                // 3. مهم جداً تحديد الـ Mode كإضافة جديدة
                user.Mode = ClsUserBussnuss.enMode.AddNew;

                // 4. نستدعي دالة الـ Save (هي الأفضل لأنها بتدير الـ Mode وتحدث الـ ID)
                if (user.Save())
                {
                    MessageBox.Show("Registered Successfully ✔️", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // تحديث إعدادات النظام أن التشغيل الأول قد انتهى
                    ClsSystemSettingsBussnus.SetFirstRunFalse();

                    // نروح للـ login
                    FrmLogin frm = new FrmLogin();
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    // لو رجعت false ده معناه إن فيه مشكلة في SQL أو الداتا لير
                    MessageBox.Show("Failed to Register. Please check database connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // عرض الخطأ بالتفصيل لو حصلت مشكلة في الكود
                MessageBox.Show($"An error occurred: {ex.Message}", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void labelIhaveAccount_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
               frmLogin.ShowDialog();
        }

        private void TextBoxEmail_Validating(object sender, CancelEventArgs e)
        {
            // نمط الـ Regex للإيميل القياسي
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (string.IsNullOrWhiteSpace(TextBoxEmail.Text))
            {
                // إذا كان الحقل فارغاً (اختياري: يمكنك إلغاء هذا الشرط لو الحقل مش إجباري)
                e.Cancel = true;
                errorProvider1.SetError(TextBoxEmail, "البريد الإلكتروني مطلوب!");
            }
            else if (!Regex.IsMatch(TextBoxEmail.Text, emailPattern))
            {
                // إذا كان الإيميل غير مطابق للصيغة
                e.Cancel = true; // تمنع المستخدم من الانتقال لعنصر آخر حتى يصحح الخطأ
                errorProvider1.SetError(TextBoxEmail, "برجاء إدخال بريد إلكتروني صحيح (مثال: name@example.com)");
            }
            else
            {
                // إذا كان كل شيء تمام، احذف الخطأ
                e.Cancel = false;
                errorProvider1.SetError(TextBoxEmail, "");
            }
        }



      

        private void TextBoxPassword_Validating(object sender, CancelEventArgs e)
        {
            // نمط Regex: 8 خانات، حرف كبير، حرف صغير، ورقم
            string passwordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$";

            if (string.IsNullOrWhiteSpace(TextBoxPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TextBoxPassword, "كلمة المرور مطلوبة!");
            }
            else if (!Regex.IsMatch(TextBoxPassword.Text, passwordPattern))
            {
                e.Cancel = true;
                errorProvider1.SetError(TextBoxPassword, "يجب أن تتكون كلمة المرور من 8 خانات على الأقل، وتحتوي على حرف كبير، حرف صغير، ورقم.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(TextBoxPassword, "");
            }
        }
    }
}
