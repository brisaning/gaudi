[].forEach.call(document.getElementsByClassName('mvc-grid'), function (element) {
    new MvcGrid(element);
});

var ConsultasSNSJS = {
  
    back: {
       
        url: '',
        load: function () {
            debugger
            jsUtils.loadContent(this.url);
        }
    },
    details: {
        url: '',
        load: function (id) {
            debugger
            jsUtils.loadContent(this.url + '/' + id);
        }
    },
    criterios: {
        url: '',
        load: function (id) {
            debugger
            jsUtils.loadContent(this.url + '/' + id);
        }
    },
    RptAuditoria: {
        url: '',
        load: function (id) {
            debugger
            jsUtils.loadContent(this.url + '/' + id);
        },
        AuditoriaFirmado: {
            url: '',
            open: function (id) {
                debugger
                jsUtils.openModal('', this.url + '/' + id);
            },
        }
    },
    AuditoriaArchivos: {
        url: '',
        open: function (id) {
            debugger
            jsUtils.openModal('', this.url + '/' + id);
        }
    },
    HistoriaAuditoriaConsulta: {
        url: '',
        open: function (id) {
            jsUtils.openModal('', this.url + '/' + id);
        }
    }

}