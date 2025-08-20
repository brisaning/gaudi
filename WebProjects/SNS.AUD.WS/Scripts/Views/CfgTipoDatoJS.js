[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgTipoDatoJS = {
    id: '',
    url: '',
    urlCfgConjuntoDatos: '',
    open: function () {
        jsUtils.loadContent(this.url);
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
            jsUtils.showAlert("success", "Tipo Dato creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgTipoDatoGrid')).reload();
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
            jsUtils.showAlert("success", "Tipo Dato Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgTipoDatoGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    valorTipo: {
        open: function (id,label) {
            CfgTipoDatoJS.id = id;
            this.reload();
            $("#h3Valores").html("Valores - " + label);
        },
        reload: function () {
            var grid = new MvcGrid(document.querySelector('#CfgValorTipoGrid'));
            grid.query.set('id', CfgTipoDatoJS.id);
            grid.reload();
            $("#AddValorTipoBtn").prop('disabled', false);
        },
        add: {
            url: '',
            apiUrl: '',
            apiToken: '',
            open: function () {
                jsUtils.openModal('', this.url + '/' + CfgTipoDatoJS.id)
            },
            submit: function () {
                var obj = ApiClient.SerializeObject("#AddForm");
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Valor creado");
                jsUtils.closeModal();
                CfgTipoDatoJS.valorTipo.reload();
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
                jsUtils.showAlert("success", "Valor Actualizado");
                jsUtils.closeModal();
                CfgTipoDatoJS.valorTipo.reload();
            },
            onError: function (data) {

                jsUtils.showAlert("error", data.responseText); return null;
            }
        },

    }

}