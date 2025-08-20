[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var AspNetUserJS = {
    userId: '',
    callBackUrl: '',
    add: {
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
            jsUtils.showAlert("success", "Usuario creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#AspNetUserGrid')).reload();
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    edit: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
        submit: function () {
            debugger
            var obj = ApiClient.SerializeObject("#EditForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Usuario Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#AspNetUserGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    verifyEmail: {
        url: '',
        apiUrl: '',
        apiToken: '',
        callBackUrl: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
        submit: function (id) {
            var obj = ApiClient.SerializeObject("#EditForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Email Verificado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#AspNetUserGrid')).reload();
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    roles: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
        submit: function (id, check) {
            debugger
            var obj = {
                UserId: AspNetUserJS.userId,
                Id: id,
                activo: check.checked
            }
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Se asigno correctamente el Rol");
            new MvcGrid(document.querySelector('#AspNetUserGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    vigilados: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function (id) {
            jsUtils.openModal('lg', this.url + '/' + id);
        },
        load: function () {
            var grid = new MvcGrid(document.querySelector('#VigiladosGrid'));
            grid.query.set('nit', $("#nit").val());
            grid.query.set('razonSocial', $("#razonSocial").val());
            grid.reload();
        },
        submit: function (id, check) {
            debugger
            var obj = {
                IdAspNetUsers: AspNetUserJS.userId,
                IdGnVigilado: id,
                activo: check.checked
            }
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Se asigno correctamente el Rol");
            new MvcGrid(document.querySelector('#AspNetUserGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    }
}