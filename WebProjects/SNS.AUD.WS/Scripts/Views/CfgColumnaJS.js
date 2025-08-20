[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgColumnaJS = {
    add: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            jsUtils.openModal('', this.url);
        },
        open: function () {
            jsUtils.openModal('', this.url);
        },
        submit: function () {
            debugger
            var obj = ApiClient.SerializeObject("#AddForm");
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Columna Creada");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgColumnaGrid')).reload();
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
            jsUtils.showAlert("success", "Columna Atualizada");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgColumnaGrid')).reload();
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    validacion: {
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
                jsUtils.showAlert("success", "Validación Creada");
                jsUtils.closeModal();
                new MvcGrid(document.querySelector('#CfgValidacionGrid')).reload();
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
                jsUtils.openModal('', this.url + '/' + id)
            },
            submit: function () {
                var obj = ApiClient.SerializeObject("#EditForm");

                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Validación Actualizada");
                jsUtils.closeModal();
                new MvcGrid(document.querySelector('#CfgValidacionGrid')).reload();
            },
            onError: function (data) {
                jsUtils.showAlert("error", data.responseText); return null;
            }
        }
    },
    back: {
        url: '',
        load: function () {
            jsUtils.loadContent(this.url);
        }
    },
}