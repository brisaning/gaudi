[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var VerificacionJS = {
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
            VerificacionJS.back.load();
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
    },
    criterios: {
        url: '',
        load: function (id) {
            jsUtils.loadContent(this.url + '/' + id);
        }
    },
    criteriosConsulta: {
        url: '/ConsultasSNS/VerificacionConsulta',
        load: function (id) {
            jsUtils.loadContent(this.url + '/' + id);
        }
    },
    RptAuditoria: {
        url: '',
        load: function (id) {
            jsUtils.loadContent(this.url + '/' + id);
        },
        AuditoriaFirmado: {
            url: '',
            open: function (id) {
                jsUtils.openModal('', this.url + '/' + id);
            },
            add: {
                apiUrl: '',
                apiToken: '',
                submit: function () {
                    var file = document.querySelector('#Archivo').files[0];
                    if (file == null) {
                        jsUtils.showAlert("error", "Por favor seleccione el archivo");
                        return null;
                    }

                    var dots = file.name.split(".");
                    var fileType = "." + dots[dots.length - 1];

                    if (fileType.toUpperCase() != ".PDF") {
                        jsUtils.showAlert("error", "Por favor seleccione una archivo de extensión .pdf");
                        return null;
                    }

                    if (file.size >= 4 * 1024 * 1024) {
                        jsUtils.showAlert("error", "Por favor seleccione una archivo de máximo 4 MB");
                        return;
                    }

                    var obj = $("#AddForm").serializeObject();
                    jsUtils.showProgress();

                    obj.Nombre = file.name;
                    var reader = new FileReader();
                    reader.readAsDataURL(file);
                    reader.onload = function () {
                        obj.ContenidoArchivo = reader.result.split(',')[1]
                        VerificacionJS.RptAuditoria.AuditoriaFirmado.add.load(obj);
                    };
                    reader.onerror = function (error) {
                        console.log('Error: ', error);
                    };
                },
                load: function (obj) {
                    ApiClient.AjaxPost(JSON.stringify(obj), this);
                },
                onSuccess: function (data) {
                    jsUtils.showAlert("success", "Registro Creado");
                    new MvcGrid(document.querySelector('#VeriAuditoriaFirmadoGrid')).reload();
                },
                onError: function (data) {
                    jsUtils.showAlert("error", data.responseText); return null;
                }
            }
        }
    },
    AuditoriaArchivos: {
         url: '',
        
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        },
        add: {
            apiUrl: '',
            apiToken: '',
            submit: function () {
                var file = document.querySelector('#Archivo').files[0];
                if (file == null) {
                    jsUtils.showAlert("error", "Por favor seleccione el archivo");
                    return null;
                }

                var dots = file.name.split(".");
                var fileType = "." + dots[dots.length - 1];

                if (fileType.toUpperCase() != ".PDF") {
                    jsUtils.showAlert("error", "Por favor seleccione una archivo de extensión .pdf");
                    return null;
                }

                if (file.size >= 4 * 1024 * 1024) {
                    jsUtils.showAlert("error", "Por favor seleccione una archivo de máximo 4 MB");
                    return;
                }

                var obj = $("#AddForm").serializeObject();
                jsUtils.showProgress();

                obj.Nombre = file.name;
                var reader = new FileReader();
                reader.readAsDataURL(file);
                reader.onload = function () {
                    obj.ContenidoArchivo = reader.result.split(',')[1]
                    VerificacionJS.AuditoriaArchivos.add.load(obj);
                };
                reader.onerror = function (error) {
                    console.log('Error: ', error);
                };
            },
            load: function (obj) {
                ApiClient.AjaxPost(JSON.stringify(obj), this);
            },
            onSuccess: function (data) {
                jsUtils.showAlert("success", "Registro Creado");
                new MvcGrid(document.querySelector('#VeriAuditoriaArchivosGrid')).reload();
            },
            onError: function (data) {
                jsUtils.showAlert("error", data.responseText); return null;
            }
        }
    },
    verHistoriaAuditoria: {
        url: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        }
    }
}