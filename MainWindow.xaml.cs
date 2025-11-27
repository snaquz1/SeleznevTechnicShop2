using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

/*================================================================================*/

using System.Data ;

using System.Data.SqlClient ;

/*================================================================================*/

namespace Programs
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>

/*================================================================================*/

class Record

{  public int  Id { get ; set ; }

   public String  Name { get ; set ; }

   public String  Brand { get ; set ; }

   public String  Price { get ; set ; }
   
   public String Quanity { get ; set ; }

   public Record( int Id , String Name, String Brand, String Price, String Quanity)

   {  this.Id = Id ;

      this.Name = Name ;
      this.Brand = Brand ;
      this.Price = Price ;
      this.Quanity = Quanity ;
   }
}

/*================================================================================*/

public partial class MainWindow : Window

{  SqlConnection  conn ;

   SqlCommand  cmd ;

   SqlDataAdapter  adapter ;

   DataTable  dt ;

   DataRow  dr ;

   List<Record>  RecordList ;

   String  ConStr = @"Server=DESKTOP-SC1VQMU\SQLEXPRESS;" +
                    "DataBase=seleznev;" +
                    "Integrated Security=true;" +
                    "Persist Security Info=false;" ;

   String  SelectText = "Select * From technic;" ;

   String  InsertText = "Insert Into technic Values ( @Id, @Name, @Brand, @Price, @Quanity) ;" ;

   String  UpdateText = "Update technic Set Name = @Name, Brand = @Brand, Price = @Price, Quanity = @Quanity Where Id = @Id ;" ;

   String  DeleteText = "Delete From technic Where Id = @Id ;" ;

   int  i , n ;

/*================================================================================*/

public MainWindow()

{  InitializeComponent() ;
            

   conn = new SqlConnection() ;

   conn.ConnectionString = ConStr ;

   cmd = new SqlCommand() ;

   cmd.Connection = conn ;

   adapter = new SqlDataAdapter() ;

   dt = new DataTable() ;

   RecordList = new List<Record>() ;
}

/*================================================================================*/

void Select()

{  dg.ItemsSource = null ;

   dt.Clear() ;

   RecordList.Clear() ;

   cmd.CommandText = SelectText ;

   adapter.SelectCommand = cmd ;

   adapter.Fill(dt) ;

   for ( i=0 ; i <= dt.Rows.Count - 1 ; i++ )

    RecordList.Add(new Record(
            dt.Rows[i][0] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[i][0]),
            dt.Rows[i][1] == DBNull.Value ? string.Empty : dt.Rows[i][1].ToString(),
            dt.Rows[i][2] == DBNull.Value ? string.Empty : dt.Rows[i][2].ToString(),
            dt.Rows[i][3] == DBNull.Value ? string.Empty : dt.Rows[i][3].ToString(),
            dt.Rows[i][4] == DBNull.Value ? string.Empty : dt.Rows[i][4].ToString()
        ));

            dg.ItemsSource = RecordList ;
}

/*================================================================================*/

private void MISelect_Click(object sender, RoutedEventArgs e)

{  Select() ;
}

/*================================================================================*/

private void MIInsert_Click(object sender, RoutedEventArgs e)

{  cmd.CommandText = SelectText ;

   adapter.SelectCommand = cmd ;

   adapter.Fill(dt) ;

   cmd.CommandText = InsertText ;

   cmd.Parameters.Add( "@Id" , SqlDbType.Int , 4 , "Id" ) ;
   cmd.Parameters.Add("@Name", SqlDbType.Char, 20, "Name");
   cmd.Parameters.Add("@Brand", SqlDbType.Char, 20, "Brand");
   cmd.Parameters.Add("@Price", SqlDbType.Int, 4, "Price");
   cmd.Parameters.Add("@Quanity", SqlDbType.Int, 4, "Quanity");

   dr = dt.NewRow() ;

   dr[0] = Convert.ToInt32( EId.Text ) ;

   dr[1] = EName.Text ;

   dr[2] = EBrand.Text ;

   dr[3] = Convert.ToInt32(EPrice.Text);
   dr[4] = Convert.ToInt32(EQuanity.Text);

   dt.Rows.Add(dr) ;

   adapter.InsertCommand = cmd ;

   adapter.Update(dt) ;

   cmd.Parameters.Clear() ;

   Select() ;
}

/*================================================================================*/

private void MIUpdate_Click(object sender, RoutedEventArgs e)

{  cmd.CommandText = SelectText ;

   adapter.SelectCommand = cmd ;

   adapter.Fill(dt) ;

   cmd.CommandText = UpdateText ;

   cmd.Parameters.Add("@Id", SqlDbType.Int, 4, "Id");
   cmd.Parameters.Add("@Name", SqlDbType.Char, 20, "Name");
   cmd.Parameters.Add("@Brand", SqlDbType.Char, 20, "Brand");
   cmd.Parameters.Add("@Price", SqlDbType.Int, 4, "Price");
   cmd.Parameters.Add("@Quanity", SqlDbType.Int, 4, "Quanity");

   n = dg.SelectedIndex ;

   dt.Rows[n][1] = EName.Text ;

   dt.Rows[n][2] = EBrand.Text ;

   dt.Rows[n][3] = EPrice.Text ;
   dt.Rows[n][4] = EQuanity.Text ;

   adapter.UpdateCommand = cmd ;

   adapter.Update(dt) ;

   cmd.Parameters.Clear() ;

   Select() ;
}

/*================================================================================*/

private void MIDelete_Click(object sender, RoutedEventArgs e)

{  cmd.CommandText = SelectText ;

   adapter.SelectCommand = cmd ;

   adapter.Fill(dt) ;

   cmd.CommandText = DeleteText ;

   cmd.Parameters.Add( "@Id" , SqlDbType.Int , 4 , "Id" ) ;

   n = dg.SelectedIndex ;

   dt.Rows[n].Delete() ;

   adapter.DeleteCommand = cmd ;

   adapter.Update(dt) ;

   cmd.Parameters.Clear() ;

   Select() ;
}

        /*================================================================================*/

private void dg_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
{
    n = dg.SelectedIndex;
    if (n == -1) return;

    EId.Text = Convert.ToString(dt.Rows[n][0]);
    EName.Text = Convert.ToString(dt.Rows[n][1]);
    EBrand.Text = Convert.ToString(dt.Rows[n][2]);
    EPrice.Text = Convert.ToString(dt.Rows[n][3]);
    EQuanity.Text = Convert.ToString(dt.Rows[n][4]);
}

        /*================================================================================*/

        private void MIClear_Click(object sender, RoutedEventArgs e)

{  dg.ItemsSource = null ;

   EId.Text = null ;

   EName.Text = null ;

   EBrand.Text = null ;

   EPrice.Text = null ;

   EQuanity.Text = null ;
}

/*================================================================================*/

private void MITools_Click(object sender, RoutedEventArgs e)

{  MessageBox.Show( "1. Язык прогроммирования : C#" + "\n\n" +
                    "2. Библиотека : WPF" + "\n\n" +
                    "3. MSSQL Server" ,
                    "Tools"
                  ) ;
}

/*================================================================================*/

private void MIAbout_Click(object sender, RoutedEventArgs e)

{  MessageBox.Show( "1. Тема : Своя" + "\n\n" +
                    "2. Автор : Селезнев" ,
                    "About"
                  ) ;   
}

}

}
