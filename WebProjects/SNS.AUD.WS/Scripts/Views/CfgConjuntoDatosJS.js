[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgConjuntoDatosJS = {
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
            jsUtils.showAlert("success", "Conjunto de Datos creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgConjuntoDatosGrid')).reload();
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
            var obj = ApiClient.SerializeObject("#EditForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Conjunto de Datos Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgConjuntoDatosGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    back: {
        url: '',
        load: function () {
            jsUtils.loadContent(this.url);
        }
    },
    columnas:
    {
        url: '',
        load: function (id) {
            jsUtils.loadContent(this.url + '/' + id);
        }
    },
    plantilla:
    {
        url: '',
        load: function (id) {
            jsUtils.loadContent(this.url + '/' + id);
        }
    },
    muestra:
    {
        url: '',
        load: function (id) {            
            jsUtils.loadContent(this.url + '/' + id);
        }
    }
}