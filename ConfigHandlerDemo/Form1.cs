using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Configuration;

namespace DaBo.ConfigHandlerDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Get the section handler and get the list of DataLayers
            txtOutput.Text = "";
            List<DataLayer> dataLayers = (List<DataLayer>)ConfigurationSettings.GetConfig("dataLayers");
            //Now show this to the user in the text box
            StringBuilder sb = new StringBuilder();
            foreach(DataLayer dl in dataLayers){
                sb.AppendLine("LayerName: " + dl.LayerName + " Source: " + dl.Source );
                foreach (string fld in dl.FieldNames)
                {
                    sb.AppendLine("   Field: " + fld );
                }
            }

            txtOutput.Text = sb.ToString();
        }

      
    }
}