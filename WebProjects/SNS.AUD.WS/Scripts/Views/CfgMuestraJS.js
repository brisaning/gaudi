[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgMuestraJS = {
    id: '',
    backUrl: '',
    loadBack: function () {
        jsUtils.loadContent(this.backUrl);
    },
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
            jsUtils.showAlert("success", "Clasificación creada");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgMuestraGrid')).reload();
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
            jsUtils.showAlert("success", "Clasificación Actualizada");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgMuestraGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    columna: {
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
                jsUtils.showAlert("success", "Columna creada");
                jsUtils.closeModal();
                new MvcGrid(document.querySelector('#CfgColumnaMuestraGrid')).reload();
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
                jsUtils.openModal('', this.url + '?idCfgColumna=' + id);
            },
            submit: function () {
                debugger
                var obj = ApiClient.SerializeObject("#EditForm");
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Columna Actualizada");
                jsUtils.closeModal();
                new MvcGrid(document.querySelector('#CfgColumnaMuestraGrid')).reload();
            },
            onError: function (data) {
                jsUtils.showAlert("error", data.responseText); return null;
            }
        }
    },
    rango: {
        id: '',
        load: function (id, label) {
            this.id = id;
            $("#h4Rango").text("Rangos " + label);
            var grid = new MvcGrid(document.querySelector('#CfgRangoMuestraGrid'));
            grid.query.set('id', this.id);
            grid.reload();
        },
        add: {
            url: '',
            apiUrl: '',
            apiToken: '',
            open: function () {
                jsUtils.openModal('', this.url + '/' + CfgMuestraJS.rango.id);
            },
            submit: function () {
                var obj = ApiClient.SerializeObject("#AddForm");
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Rango creado");
                jsUtils.closeModal();
                new MvcGrid(document.querySelector('#CfgRangoMuestraGrid')).reload();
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
                jsUtils.showAlert("success", "Rango Actualizado");
                jsUtils.closeModal();
                new MvcGrid(document.querySelector('#CfgRangoMuestraGrid')).reload();
            },
            onError: function (data) {

                jsUtils.showAlert("error", data.responseText); return null;
            }
        }
    },
}