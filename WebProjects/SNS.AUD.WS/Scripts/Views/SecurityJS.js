[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var SecurityJS = {
    editModuloUrl: '',
    addMenuUrl: '',
    editMenuUrl: '',
    moduloRolUrl: '',
    menuRolUrl: '',
    idModulo: '',
    loadMenu: function (id,label) {
        SecurityJS.idModulo = id;
        var grid = new MvcGrid(document.querySelector('#MenusGrid'));
        grid.query.set('id', this.idModulo);
        grid.reload();
        $("#AddMenuBtn").prop('disabled', false);
        $("#h3Menu").html("Menu - " + label);
    },
    addModulo: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            jsUtils.openModal('', this.url)
        },
        submit: function () {
            var obj = ApiClient.SerializeObject("#AddForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Modulo creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#ModulosGrid')).reload();
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    editModulo: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
        submit: function () {
            
            var obj = ApiClient.SerializeObject("#EditForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {

            jsUtils.showAlert("success", "Modulo Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#ModulosGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    rolesModulo:
    {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function (id) {
            SecurityJS.idModulo = id;
            jsUtils.openModal('', this.url + '/' + id);
        },
        submit: function (id, check) {
            
            var obj = {
                idModulo: SecurityJS.idModulo,
                idRol: id,
                activo: check.checked
            }
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Se asignó correctamente el Rol");
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    addMenu: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            jsUtils.openModal('', this.url + '/' + SecurityJS.idModulo);
        },
        submit: function () {
            var obj = ApiClient.SerializeObject("#AddForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Menu creado");
            jsUtils.closeModal();
            SecurityJS.loadMenu(SecurityJS.idModulo);
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    editMenu:
    {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
        submit: function () {
            var obj = ApiClient.SerializeObject("#EditForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Menu Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#MenusGrid')).reload();
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    rolesMenu:
    {
        url: '',
        apiUrl: '',
        apiToken: '',
        idMenu : '',
        open: function (id) {
            
            this.idMenu = id;
            jsUtils.openModal('', this.url + '/' + id);
        },
        submit: function (id, check) {
            
            var obj = {
                idMenu: this.idMenu,
                idRol: id,
                activo: check.checked
            }
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Se asigno correctamente el Rol");
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    }
}