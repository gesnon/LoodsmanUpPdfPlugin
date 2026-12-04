using Ascon.Plm.Loodsman.PluginSDK;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Interop;

namespace LoodsmanUpPdfPlugin
{
    [LoodsmanPlugin]
    public sealed class PluginEntry : ILoodsmanNetPlugin
    {

        public void BindMenu(IMenuDefinition menu)
        {
            // ЛОЦМАН разных версий обновляет контекст команды неодинаково.
            // null в третьем параметре официально означает постоянно доступную
            // команду; фактическое выделение проверяется непосредственно при запуске.
            menu.AddMenuItem("Создать таблички", Execute, CheckCommand);
        }

        private static void Execute(INetPluginCall context)
        {
            if (context == null || context.PluginCall == null)
            {
                System.Windows.MessageBox.Show(
                    "ЛОЦМАН не передал контекст подключённой базы данных.",
                    "Подготовка производственных файлов",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
                return;
            }

            IReadOnlyList<string> selectedIds;
            try
            {
                selectedIds = GetSelectedVersionIds(context);
            }
            catch (Exception exception)
            {
                System.Windows.MessageBox.Show(
                    "Не удалось получить выбранные объекты ЛОЦМАН. " + exception.Message,
                    "Подготовка производственных файлов",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
                return;
            }

            if (selectedIds.Count == 0)
            {
                System.Windows.MessageBox.Show(
                    "Выберите в дереве ЛОЦМАН хотя бы одну версию детали.",
                    "Подготовка производственных файлов",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
                return;
            }

            MainWindow window = new MainWindow(context, selectedIds);
            IntPtr owner = (IntPtr)context.PluginCall.ClientHandle;
            if (owner != IntPtr.Zero) new WindowInteropHelper(window).Owner = owner;
            window.ShowDialog();

        }
        private static IReadOnlyList<string> GetSelectedVersionIds(INetPluginCall context)
        {
            string rawIds = Convert.ToString(
                context.RunMethod("CGetTreeSelectedIDs", new object[0]));
            List<string> selectedIds = rawIds
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(value => value.Trim())
                .Where(value => value.Length > 0 && value != "0")
                .Distinct(StringComparer.Ordinal)
                .ToList();

            // В некоторых представлениях клиента метод множественного выбора
            // возвращает пустую строку, хотя PluginCall содержит активную версию.
            if (selectedIds.Count == 0 && context.PluginCall.IdVersion > 0)
            {
                selectedIds.Add(context.PluginCall.IdVersion.ToString());
            }

            return selectedIds;
        }
        private bool CheckCommand(INetPluginCall arg)
        {
            if (arg != null)
            {
                if (arg.PluginCall.IdVersion != 0 && arg.PluginCall.stType == "Деталь" || arg.PluginCall.stType == "Сборочная единица")
                    return true;
            }

            return false;
        }

        public void PluginLoad() { }
        public void PluginUnload() { }
        public void OnConnectToDb(INetPluginCall call) { }
        public void OnCloseDb() { }
    }
}
