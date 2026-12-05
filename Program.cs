namespace OrderTracker
{
    using OrderTracker.Data;

    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseManager.Initialize();

                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "OrderTracker - Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}