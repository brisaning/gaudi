[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});
var CfgCierreAuditoriaJS = {
    back: {
        url: '',
        load: function () {
            jsUtils.loadContent(this.url);
        }
    },
    cancel: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
            submit: function () {
                var obj = ApiClient.SerializeObject("#CancelForm");
                if (obj != undefined) {
                    ApiClient.AjaxPost(JSON.stringify(obj), this);
                }

        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Auditoria Cerrada por Criterios de Calidad");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgAuditoriaCierreSnsGrid')).reload();
        },
        onError: function (data) {
            jsUtils.showAlert("error", data.responseText); return null;
        }

    }
}