 
using System.Xml;

namespace ParamFormJrxml
{
    public partial class Form1 : Form
    {
        private Button btnSelectReport;
        private DataGridView dataGridView1;
        private Label lblSelectedFile;

        public Form1()
        {
            InitializeComponent();
            DesignForm();
        }

        private void DesignForm()
        {
            // Form properties
            this.Text = "Jasper JRXML Parameter Extractor";
            this.Size = new System.Drawing.Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Button to select report
            btnSelectReport = new Button();
            btnSelectReport.Text = "Select JRXML Report";
            btnSelectReport.Size = new System.Drawing.Size(200, 40);
            btnSelectReport.Location = new System.Drawing.Point(20, 20);
            btnSelectReport.Click += BtnSelectReport_Click;
            this.Controls.Add(btnSelectReport);

            // Label to show selected file
            lblSelectedFile = new Label();
            lblSelectedFile.Text = "Selected File: None";
            lblSelectedFile.AutoSize = true;
            lblSelectedFile.Location = new System.Drawing.Point(240, 30);
            this.Controls.Add(lblSelectedFile);

            // DataGridView to display parameters
            dataGridView1 = new DataGridView();
            dataGridView1.Location = new System.Drawing.Point(20, 80);
            dataGridView1.Size = new System.Drawing.Size(740, 360);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            this.Controls.Add(dataGridView1);
        }

        private void BtnSelectReport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JRXML Files (*.jrxml)|*.jrxml";
                ofd.Title = "Select JasperReport (.jrxml)";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;
                    lblSelectedFile.Text = "Selected File: " + filePath;

                    List<JasperParameter> parameters = ExtractJasperParameters(filePath);
                    dataGridView1.DataSource = parameters;
                }
            }
        }

        private List<JasperParameter> ExtractJasperParameters(string jrxmlPath)
        {
            var parameters = new List<JasperParameter>();

            XmlDocument doc = new XmlDocument();
            doc.Load(jrxmlPath);

            // Check if the root element has a namespace
            string ns = doc.DocumentElement.NamespaceURI;

            XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("jr", ns); // assign prefix "jr" to the namespace

            // Use the namespace prefix in XPath
            XmlNodeList paramNodes = doc.SelectNodes("//jr:parameter", nsmgr);

            foreach (XmlNode node in paramNodes)
            {
                var param = new JasperParameter
                {
                    Name = node.Attributes["name"]?.Value,
                    Class = node.Attributes["class"]?.Value,
                    DefaultValueExpression = node.SelectSingleNode("jr:defaultValueExpression", nsmgr)?.InnerText
                };
                parameters.Add(param);
            }

            return parameters;
        }

    }

    public class JasperParameter
    {
        public string Name { get; set; }
        public string Class { get; set; }
        public string DefaultValueExpression { get; set; }
    }
}
