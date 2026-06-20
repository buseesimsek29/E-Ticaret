using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace e_ticaret
{
    public partial class Form_CustomerProduct : Form
    {
        public Form_CustomerProduct()
        {
            InitializeComponent();
        }
        CustomerDbContext db=new CustomerDbContext();


        private void btn_listele_Click(object sender, EventArgs e)
        {
            try
            {
                var list = db.CustomerProducts.Include(cp => cp.Customer).Include(cp => cp.Product.Category).Select(cp => new
                {
                    cp.cuspro_id,
                    MüşteriAdı = cp.Customer.customer_name,
                    MüşteriSoyadı = cp.Customer.customer_surname,
                    ÜrünAdı = cp.Product.product_name,
                    ÜrünFiyatı = cp.Product.product_price,
                    kategori = cp.Product.Category.category_name,

                }).ToList();

                dataGridView1.DataSource = list;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.Columns["cuspro_id"].Visible = false;
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata ={ex.Message}");
            }
        }

        private void Form_CustomerProduct_Load(object sender, EventArgs e)
        {
            lbl_1.Visible = false;
            lbl_2.Visible = false;
            try
            {
                combo_customer.DataSource = db.Customers.OrderBy(c => c.customer_name).Select(c => new
                {
                    c.customer_id,
                    FullName = c.customer_name + " " + c.customer_surname
                })
                    .ToList();

                combo_customer.DisplayMember = "FullName";
                combo_customer.ValueMember = "customer_id";

                combo_product.DataSource = db.Products.Include(p => p.Category).OrderBy(p => p.product_name).Select(p => new
                {
                    p.product_id,
                    ProductInfo = p.product_name + "-" + p.product_price + "₺ (" + p.Category.category_name + ")"
                })
                    .ToList();
                combo_product.DisplayMember = "ProductInfo";
                combo_product.ValueMember = "product_id";
                btn_listele.PerformClick();


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata={ex.Message}");
                
            }
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {
                int selectedcustomerid = (int)combo_customer.SelectedValue;
                int selectedproductid = (int)combo_product.SelectedValue;

                var newRecord = new CustomerProduct
                {
                  customer_id=selectedcustomerid,
                  product_id=selectedproductid
                };
                db.CustomerProducts.Add(newRecord);
                db.SaveChanges();
                MessageBox.Show("kayıt başarıyla eklendi");

                btn_listele.PerformClick();

            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata= {ex.Message}");
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult sonuc = MessageBox.Show(
                    "silmek istediğinize emin misiniz ?", "silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (sonuc == DialogResult.Yes)
                {
                    if(dataGridView1.CurrentRow != null)
                    {
                        int selectedid = Convert.ToInt32(dataGridView1.CurrentRow.Cells["cuspro_id"].Value);

                        var recordToDelete = db.CustomerProducts.Find(selectedid);
                        if(recordToDelete != null)
                        {
                            db.CustomerProducts.Remove(recordToDelete);
                            db.SaveChanges();

                            MessageBox.Show("kayıt başarıyla silindi");

                            btn_listele.PerformClick();
                        }
                        else
                        {
                            MessageBox.Show("kayıt bulunamadı");
                        }
                    }

                   

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void rd_1_CheckedChanged(object sender, EventArgs e)
        {
            lbl_1.Visible = true;
            lbl_2.Visible = false;
            try
            {
                if (rd_1.Checked)
                {
                    var result = db.CustomerProducts.GroupBy(cp => new
                    {
                        cp.Customer.customer_id,
                        cp.Customer.customer_name,
                        cp.Customer.customer_surname
                    })
                        .Select(g => new
                        {
                            FulName = g.Key.customer_name + " " + g.Key.customer_surname,
                            TotalCount = g.Count()
                        })
                        .OrderByDescending(x => x.TotalCount).FirstOrDefault();

                    if (result != null)
                    {
                        lbl_1.Text = $"{result.FulName} {result.TotalCount} ürün almış";
                    }
                    else
                    {
                        lbl_1.Text = "kayıt bulunamadı";
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void rd_2_CheckedChanged(object sender, EventArgs e)
        {
            lbl_1.Visible = false;
            lbl_2.Visible = true;
            try
            {
                if (rd_2.Checked)
                {
                    var result = db.CustomerProducts.Include(cp => cp.Product).GroupBy(cp => new
                    {
                        cp.Customer.customer_id,
                        cp.Customer.customer_name,
                        cp.Customer.customer_surname
                    })
                        .Select(g => new
                        {
                            FullName = g.Key.customer_name + " " + g.Key.customer_surname,
                            TotalPrice = g.Sum(cp => cp.Product.product_price)
                        }).OrderByDescending(x => x.TotalPrice)
                        .FirstOrDefault();

                    if (result!=null)
                    {
                        lbl_2.Text = $"{result.FullName} {result.TotalPrice} TL";

                    }
                    else
                    {
                        lbl_2.Text = "kayıt bulunamadı";
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata = {ex.Message}");
            }
        }

        private void btn_form_customer_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            this.Hide();
            frm.ShowDialog();
            this.Close();
        }
    }
}

