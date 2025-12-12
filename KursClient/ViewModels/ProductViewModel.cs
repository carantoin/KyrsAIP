using KursClient.Models;
using KursClient.Services;
using KursClient.Utills;
using KursClient.Views;
using KursProjectISP31.Utills;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace KursClient.ViewModels
{
    public class ProductViewModel:ViewModelBase
    {
        private ProductService productService;
        private ObservableCollection<Product> productList;
        public ObservableCollection<Product> ProductList
        {
            get { return productList; }
            set
            {
                if (ProductList != value)
                {
                    productList = value;
                    OnPropertyChanged(nameof(ProductList));
                }
            }
        }

        private Product selected;
        public Product Selected
        {
            get { return selected; }
            set
            {
                selected = value;
                OnPropertyChanged(nameof(Selected));
            }
        }
        public ProductViewModel()
        {
            productService =new ProductService();
            Load();
        }
        private void Load()
        {
            try
            {
                ProductList = null!;
                Task<List<Product>> task = Task.Run(() =>productService.GetAll());
                ProductList =new ObservableCollection<Product> (task.Result);
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }
        private RelayCommand addCommand;
        public RelayCommand AddCommand
        {
            get
            {
                return addCommand ??
                  (addCommand = new RelayCommand(async obj =>
                  {
                      try
                      {
                          AddEditChitatel window = new AddEditChitatel(new Product());
                          if (window.ShowDialog() == true)
                          {                             
                              await productService.Add(window.Chitatel);
                              Load();
                          }
                      }
                      catch { }
                  }));
            }
        }
        private RelayCommand editCommand;
        public RelayCommand EditCommand
        {
            get
            {
                return editCommand ??
                  (editCommand = new RelayCommand(async obj =>
                  {
                      Product chitatel = (obj as Product)!;
                      AddEditChitatel window = new AddEditChitatel(chitatel);
                      if (window.ShowDialog() == true)
                      {
                          await productService.Update(window.Chitatel);
                      }
                  }));
            }
        }
        private RelayCommand deleteCommand;
        public RelayCommand DeleteCommand
        {
            get
            {
                return deleteCommand ??
                  (deleteCommand = new RelayCommand(async obj =>
                  {
                      Product chitatel = (obj as Product)!;
                      MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить объект " + chitatel!.Name + " " +chitatel.Unit, "Удаление объекта", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                      if (result == MessageBoxResult.Yes)
                      {
                          await productService.Delete(chitatel);
                          Load();
                      }
                  }));
            }
        }
    }
}
