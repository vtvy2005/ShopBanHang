using _02_BaiTap.Models;
using Microsoft.AspNetCore.Mvc;

namespace _02_BaiTap.ViewComponents
{
    public class ProductViewComponent : ViewComponent
    {
        private readonly ProductModel _pModel;


        public ProductViewComponent(DbHelper dbHelper)
        {
            _pModel = new ProductModel(dbHelper);
        }


        public async Task<IViewComponentResult> InvokeAsync(int soLuong = 0)
        {
            var ds = _pModel.dssp();


            if (soLuong > 0)
                ds = ds.Take(soLuong).ToList();

            return await Task.FromResult(View("Product", ds));
        }

        public async Task<IViewComponentResult> ProductAsync(int soLuong = 0)
        {
            var ds = _pModel.dssp();


            if (soLuong > 0)
                ds = ds.Take(soLuong).ToList();

            return await Task.FromResult(View("Product", ds));
        }

        public async Task<IViewComponentResult> SingleAsync(string? maSP_Code = null, int soLuong = 8)
        {
            var ds = _pModel.dssp();

            if (!string.IsNullOrEmpty(maSP_Code))
                ds = ds.Where(sp => sp.MaSP_Code == maSP_Code).ToList();

            ds = ds.Take(soLuong).ToList();

            return await Task.FromResult(View("Single", ds));
        }
    }
}
