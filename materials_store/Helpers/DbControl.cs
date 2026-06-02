using materials_store.Molels;
using materials_store.Pages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace materials_store.Helpers
{
    public static class DbControl
    {
        public static User? AuthorizeUser(string login, string password)
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.Users
                    .Include(q => q.Role)
                    .Where(q => q.Login == login)
                    .Where(q => q.Password == password)
                    .FirstOrDefault();
            }
        }

        public static List<Product> GetProductsList(string search, int quantity, int price, int discount, int filter)
        {
            using (StroyContext ctx = new StroyContext())
            {
                var query = ctx.Products
                    .Include(q => q.Name)
                    .Include(q => q.MeasureUnit)
                    .Include(q => q.Supplier)
                    .Include(q => q.Manufacturer)
                    .Include(q => q.Category)
                    .Include(q => q.OrdersProducts)
                    .AsQueryable();

                if (search != "")
                {
                    foreach (string word in search.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    {
                        query = query.Where(q =>
                            q.Description.ToLower().Contains(search) ||
                            q.Name.Name.ToLower().Contains(search) ||
                            q.Supplier.Name.ToLower().Contains(search) ||
                            q.Manufacturer.Name.ToLower().Contains(search) ||
                            q.Category.Name.ToLower().Contains(search)
                            );
                    }
                }

                if (quantity == 0)
                    query = query.OrderBy(q => q.Quantity);
                else if (quantity == 1)
                    query = query.OrderByDescending(q => q.Quantity);

                if (price == 0)
                    query = query.OrderBy(q => q.Price);
                else if (price == 1)
                    query = query.OrderByDescending(q => q.Price);

                if (discount == 0)
                    query = query.OrderBy(q => q.Discount);
                else if (discount == 1)
                    query = query.OrderByDescending(q => q.Discount);


                if (filter != 0)
                    query = query.Where(q => q.ManufacturerId ==  filter);

                return query.ToList();
            }
        }

        public static List<Manufacturer> GetManufactuersList()
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.Manufacturers.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<MeasureUnit> GetMeasureUnitsList()
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.MeasureUnits.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<Category> GetCategoriesList()
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.Categories.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<Supplier> GetSuppliersList()
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.Suppliers.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<ProductNaming> GetProductNamingsList()
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.ProductNamings.OrderBy(q => q.Id).ToList();
            }
        }

        public static List<OrdersProduct> GetOrdersList()
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.OrdersProducts
                    .Include(q => q.Order)
                    .Include(q => q.Order.PickupPoint)
                    .Include(q => q.Order.Status)
                    .Include(q => q.Order.User)
                    .Include(q => q.Product)
                    .ToList();
            }
        }

        public static List<User> GetClientsList()
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.Users
                    .Include(q => q.Role)
                    .Where(q => q.RoleId == 3)
                    .OrderBy(q => q.Id)
                    .ToList();
            }
        }

        public static List<Status> GetStatusesList()
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.Statuses
                    .OrderBy(q => q.Id)
                    .ToList();
            }
        }

        public static List<PickupPoint> GetPickupPointsList()
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.PickupPoints
                    .OrderBy(q => q.Id)
                    .ToList();
            }
        }
        public static List<Product> GetProductsList()
        {
            using (StroyContext ctx = new StroyContext())
            {
                return ctx.Products
                    .OrderBy(q => q.Id)
                    .ToList();
            }
        }

        public static void CreateEditOrder(OrdersProduct ordersProduct, CreateEditOrdersPage page)
        {
            using (StroyContext ctx = new StroyContext())
            {
                ordersProduct = ctx.OrdersProducts.Find(ordersProduct.Id);

                ordersProduct.ProductId = (page.ProductsList.SelectedItem as Product).Id;
                ordersProduct.Quantity = Convert.ToInt32(page.QuantityBox.Text);

                ctx.SaveChanges();

                Order order = ctx.Orders.Find(ordersProduct.OrderId);
                order.Code = page.CodeBox.Text;
                order.OrderDate = DateOnly.FromDateTime(page.OrderDatePicker.SelectedDate.Value);
                order.DeliveryDate = DateOnly.FromDateTime(page.DeliberyDatePicker.SelectedDate.Value);
                order.StatusId = (page.StatusesList.SelectedItem as Status).Id;
                order.UserId = (page.ClientsList.SelectedItem as User).Id;
                order.PickupPointId = (page.PickupPointsList.SelectedItem as PickupPoint).Id;
                ctx.SaveChanges();
            }
        }

        public static void CreateEditOrder(CreateEditOrdersPage page)
        {
            using (StroyContext ctx = new StroyContext())
            {
                var order = ctx.Orders.Add(new Order(
                    DateOnly.FromDateTime(page.OrderDatePicker.SelectedDate.Value),
                    DateOnly.FromDateTime(page.DeliberyDatePicker.SelectedDate.Value),
                    (page.PickupPointsList.SelectedItem as PickupPoint).Id,
                    (page.ClientsList.SelectedItem as User).Id,
                    page.CodeBox.Text,
                    (page.StatusesList.SelectedItem as Status).Id
                    ));

                ctx.SaveChanges();

                Order createdOrder = order.Entity;

                ctx.OrdersProducts.Add(new OrdersProduct(
                    createdOrder.Id,
                    (page.ProductsList.SelectedItem as Product).Id,
                    Convert.ToInt32(page.QuantityBox.Text)
                    ));

                ctx.SaveChanges();
            }
        }

        public static void DestroyOrder(OrdersProduct ordersProduct)
        {
            using (StroyContext ctx = new StroyContext())
            {
                ctx.OrdersProducts.Remove(ordersProduct);
                ctx.SaveChanges();
            }
        }
    }
}
