[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var CfgHallazgoJS = {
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
            jsUtils.showAlert("success", "Hallazgo Datos creado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgHallazgoGrid')).reload();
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
            jsUtils.showAlert("success", "Hallazgo Actualizado");
            jsUtils.closeModal();
            new MvcGrid(document.querySelector('#CfgHallazgoGrid')).reload();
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
    }
}