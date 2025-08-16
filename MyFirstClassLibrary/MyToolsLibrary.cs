using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.ComponentModel;
using System.Security.Permissions;
namespace MyFirstClassLibrary
{
     public class MyToolsLibrary
    {

       
        public static int IsNumberNegative(int Number) { 
            
            //this code to check if the number is zero or negative
            if (Number > 0)
            {
                return Convert.ToInt32(-1*Number); //if the number is positive, return the negative of the number
            }
            return Number ;
           
        }

        public static int IsNumberPositive(int Number)
        {
            if (IsNumberNegative(Number)<0)
            {
        return Convert.ToInt32(-1 * Number); //if the number is negative, return the positive of the number
            }
            return Number; //if the number is zero or positive, return the number
        }

   

        //this code the DataTable -----------------------------------------------------------------
        //{
        public static bool DataTableIsNullOrEmpty(DataTable table)
        {
            //this is the code to check if the DataTable is null or empty
            if (table == null || table.Rows.Count == 0)
            {
                return true; //if the DataTable is null or empty, return true
            }
            return false; //if the DataTable is not null or empty, return false
        }
        public static DataTable DataTableAddingData(DataTable Tabel)
        {
          

            //this is the code to check if the DataTable is null or empty
            if (DataTableIsNullOrEmpty(Tabel))
            {
                return null; //if the DataTable is null or empty, return null
            }

            DataTable newTable = new DataTable(); //create a new DataTable
            try
            {
                newTable = Tabel ; //add the DataTable
            }
            catch (Exception ex)
            {
                return null;
            }
            return newTable; //return the DataTable with the new row added
        }

      


        //}






        //this code the FileDialog and Folder or file -----------------------------------------------------------------
        //{

        public static bool FolderExists(string destinationFolderPath)
        {
            //this is the code to check if the folder exists or not 
            if (Directory.Exists(destinationFolderPath))
            {
                return true;
            }
         
            return false;
        }
        public static bool FolderAdding(string destinationFolderPath)
        {
            //this is the code to check if the folder exists or not 
            if (!FolderExists(destinationFolderPath))
            {
                //this is code to create the folder if it does not exist 
                Directory.CreateDirectory(destinationFolderPath);

                return true;
            }

            MessageBox.Show("هناك مشكله في الأنشاء ");
            return false;
        }

        public static bool FolderDeleting(string destinationFolderPath)
        {
                       //this is the code to check if the folder exists or not 
            if (FolderExists(destinationFolderPath))
            {
                //this is code to delete the folder if it exists 
                Directory.Delete(destinationFolderPath, true);
                return true;
            }
            MessageBox.Show("هناك مشكله في الحذف ");
            return false;
        }

        public static bool FileExists(string destinationFilePath)
        {
            //this is the code to check if the file exists or not 
            if (File.Exists(destinationFilePath))
            {
                return true;
            }
            return false;
        }
        public static bool FileAdding(string destinationFilePath)
        {
            //this is the code to check if the file exists or not 
            if (!FileExists(destinationFilePath))
            {
                //this is code to create the file if it does not exist 
                File.Create(destinationFilePath);
                return true;
            }
            MessageBox.Show("هناك مشكله في الأنشاء ");
            return false;
        }
       
        public  static bool FileDeleting(string destinationFilePath)
        {
            //this is the code to check if the file exists or not 
            if (FileExists(destinationFilePath))
            {
                //this is code to delete the file if it exists 
                File.Delete(destinationFilePath);
                return true;
            }
            MessageBox.Show("هناك مشكله في الحذف ");
            return false;
        }


        public static string GetPahtFromDialog(OpenFileDialog FileDialog)
        {//take any Path you want have it 
            FileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            if (FileDialog.ShowDialog() == DialogResult.OK)
            {
                return FileDialog.FileName;
            }

            MessageBox.Show("لا يتوفر المسار");
            return null;

        }


        //}


        //this code the DateTimePicker -----------------------------------------------------------------
        //{

        public static bool DateTimePickerDefaultValueYearsMinusFromCurrentYear(DateTimePicker DTP, short YearsSubtractFromCurrentYear)
        {
          short Years = Convert.ToInt16(IsNumberNegative(YearsSubtractFromCurrentYear));
            if (Years == 0) { return false;//if the age is 0 ,return false
            }
            try
            {
               
                DTP.Value = DateTime.Now.AddYears(Years);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public static bool DateTimePickerMaxDateTodayDateMinusNumberYears(DateTimePicker DTP,short MaxDate)
        {
            short Years = Convert.ToInt16(IsNumberNegative(MaxDate));
            if (Years == 0)
            {
                return false;//if the age is 0 ,return false
            }
            try
            {
                  DTP.MaxDate = DateTime.Now.AddYears(MaxDate);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;

          
            
        }
   
        
        
        
        
        //}

       //this code the ComboBox -----------------------------------------------------------------

        //{


        public static bool ComboBoxGetDataSource(ComboBox comboBox,DataTable table)
        {
            if (table == null)
            {
                return false; //if the DataTable is null, return false
            }
            try
            {
                comboBox.DataSource = table; //set the data source of the combobox to the DataTable
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public static bool ComboBoxDisplayMember(ComboBox comboBox,string DisplayMember)
        {
          
            if (comboBox.Items.Count == 0)
            {
                return false; //if the DataTable is null, return false
            }
            try
            {
               
                comboBox.DisplayMember = DisplayMember; //display data for the Databases column
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public static bool ComboBoxGetText(ComboBox comboBox, string Text)
        {
            if (comboBox.Items.Count == 0)
            {
                return false; //if the DataTable is null, return false
            }
            try
            {
          
                comboBox.Text = Text; //set the default text of the combobox to Yemen
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public static bool ComboBoxValueMember(ComboBox comboBox, string ValueMember)
        {
            if (comboBox.Items.Count == 0)
            {
                return false; //if the DataTable is null, return false
            }
            try
            {
            
                comboBox.ValueMember = ValueMember; // Take the value from Databases column
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public static bool ComboBoxDisplayMemberAndValueMember(ComboBox comboBox, DataTable Table, string Text, string DisplayMember, string ValueMember)
        {
            if(DataTableIsNullOrEmpty(Table))
            {
                return false;//if the DataTable is null, return false
            }
            try {

                ComboBoxGetDataSource(comboBox, Table);//set the data source of the combobox to the DataTable
                ComboBoxGetText(comboBox,Text);//set the default text of the combobox to Yemen
                ComboBoxDisplayMember(comboBox,DisplayMember);//display data for the Databases column
                ComboBoxValueMember(comboBox,ValueMember);// Take the value from Databases column
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
            
            }



        //}
    }
}
