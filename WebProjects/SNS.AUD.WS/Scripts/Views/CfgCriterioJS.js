[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgCriterioJS = {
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
            jsUtils.showAlert("success", "Criterio creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgCriterioGrid')).reload();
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
            jsUtils.showAlert("success", "Criterio Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgCriterioGrid')).reload();
        },
        onError: function (data) {

            jsUtils.showAlert("error", data.responseText); return null;
        }
    },
    conjuntoDatos:
    {
        url: '',
        load: function (id) {
            jsUtils.loadContent(this.url + '/' + id);
        }
    },
    hallazgos:
    {
        url: '',
        load: function (id) {
            jsUtils.loadContent(this.url + '/' + id);
        }
    }
}