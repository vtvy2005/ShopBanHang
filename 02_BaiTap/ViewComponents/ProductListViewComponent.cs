using _02_BaiTap.Models;
using Microsoft.AspNetCore.Mvc;

namespace _02_BaiTap.ViewComponents
{
    public class ProductListViewComponent : ViewComponent
    {
        

        private readonly ProductModel _pModel;

       
        public ProductListViewComponent(DbHelper dbHelper)
        {
            _pModel = new ProductModel(dbHelper);
        }

       
        public async Task<IViewComponentResult> InvokeAsync( int soLuong=8 )
        {
            var ds = _pModel.dssp();
                ds = ds.Take(soLuong).ToList();

            return await Task.FromResult(View("Default",ds));
        }
    }
}
