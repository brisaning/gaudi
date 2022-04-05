[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var AuditoriaJS = {
    save: {
        url: '',
        apiUrl: '',
        apiToken: '',
        open: function () {
            jsUtils.openModal('', this.url);
        },
        submit: function () {
            var obj = $("#SaveForm").serializeObject();
            ApiClient.AjaxPost(JSON.stringify(obj), this);
        },
        onSuccess: function (data) {
            jsUtils.showAlert("success", "Operación Realizada");
            jsUtils.closeModal();
            AuditoriaJS.back.load();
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
    details: {
        url: '',
        load: function (id) {
            jsUtils.loadContent(this.url + '/' + id);
        }
    }
    ,
    criterios: {
        url: '',
        load: function (id) {
            jsUtils.loadContent(this.url + '/' + id);
        }
    },
    rptAuditoria: {
        url: '',
        load: function (id) {
            jsUtils.loadContent(this.url + '/' + id);
        }
    }
}