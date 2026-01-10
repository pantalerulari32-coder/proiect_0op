using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BLackJack
{
    static class Program
    {

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

    
            FormStart ecranStart = new FormStart();
            if (ecranStart.ShowDialog() == DialogResult.OK)
            {
               
                if (ecranStart.SetupData != null)
                {
            
                    Application.Run(new FormJoc(ecranStart.SetupData));
                }
            }


        }

    }
} 
