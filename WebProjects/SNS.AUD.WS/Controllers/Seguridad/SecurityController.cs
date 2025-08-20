using SNS.AUD.BLL.DataContracts;
using SNS.AUD.BLL.Adapters;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SNS.AUD.WS.Controllers
{
    [Authorize]
    public class SecurityController : MasterController
    {
        public ActionResult Index()
        {
            return PartialView();
        }

        #region Modulos
        public async Task<ActionResult> ModulosGrid()
        {
            return PartialView("_ModulosGrid", await ModuloAd.Instance.GetList());
        }
        public ActionResult AddModulo()
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Modulos/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView();
        }
        public async Task<ActionResult> EditModulo(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Modulos/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            return PartialView(await ModuloAd.Instance.GetById(id));
        }
        public ActionResult RolesModulo(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Modulos/Rol");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.IdModulo = id;
            return PartialView();
        }
        public ActionResult RolesModuloGrid(Guid id)
        {
            return PartialView("_RolesModuloGrid", ModuloAd.Instance.GetRoles(id));
        }
        #endregion

        #region Menus
        public async Task<ActionResult> MenusGrid(Guid? id)
        {
            if (id.HasValue)
                return PartialView("_MenusGrid", await MenuAd.Instance.GetList(id.Value));
            else
                return PartialView("_MenusGrid", new List<MenuDC>());
        }
        public async Task<ActionResult> AddMenu(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Menus/Add/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.MenuPadre = await MenuAd.Instance.GetList(id);
            return PartialView(new MenuDC() { IdModulo = id });
        }
        public async Task<ActionResult> EditMenu(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Menus/Edit/");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            MenuDC model = await MenuAd.Instance.GetById(id);
            ViewBag.MenuPadre = await MenuAd.Instance.GetList(model.IdModulo);
            return PartialView(model);
        }
        public ActionResult RolesMenu(Guid id)
        {
            ViewBag.ApiUrl = GetApiUrl("/Api/Menus/Rol");
            ViewBag.ApiToken = GetToken(ViewBag.ApiUrl);
            ViewBag.IdMenu = id;
            return PartialView();
        }
        public ActionResult RolesMenuGrid(Guid id)
        {
            return PartialView("_RolesMenuGrid", MenuAd.Instance.GetRoles(id));
        }

        #endregion
    }
}
