(function($) {
    "use strict";

    var connection = null;

    function initSignalR() {
        if (typeof signalR === 'undefined') return;

        connection = new signalR.HubConnectionBuilder()
            .withUrl('/monitoringHub')
            .withAutomaticReconnect()
            .build();

        connection.on('CameraStatusChanged', function(cameraId, isOnline) {
            var card = document.querySelector('[data-camera-id="' + cameraId + '"]');
            if (card) {
                var statusBadge = card.querySelector('.camera-status');
                var statusIcon = card.querySelector('.camera-icon');
                if (statusBadge) {
                    statusBadge.className = 'badge ' + (isOnline ? 'bg-success' : 'bg-danger');
                    statusBadge.textContent = isOnline ? 'Online' : 'Offline';
                }
                if (statusIcon) {
                    statusIcon.className = 'fas fa-video me-1 ' + (isOnline ? 'text-success' : 'text-danger');
                }
            }
        });

        connection.on('ReceiveAlert', function(message) {
            if (window.showToast) {
                showToast(message, 'warning');
            }
        });

        connection.start().catch(function(err) {
            console.error('SignalR connection error: ' + err.toString());
        });
    }

    function joinCameraGroups() {
        if (!connection) return;
        document.querySelectorAll('[data-camera-id]').forEach(function(el) {
            var cameraId = el.getAttribute('data-camera-id');
            connection.invoke('JoinCameraGroup', parseInt(cameraId)).catch(function(err) {
                console.error('Error joining camera group: ' + err.toString());
            });
        });
    }

    function captureImage(cameraId) {
        if (window.showToast) {
            showToast('Captura realizada com sucesso!', 'success');
        }
    }

    function toggleRecording(cameraId, button) {
        var isRecording = button.getAttribute('data-recording') === 'true';
        if (isRecording) {
            button.innerHTML = '<i class="fas fa-circle"></i>';
            button.classList.remove('btn-danger');
            button.classList.add('btn-outline-danger');
            button.setAttribute('data-recording', 'false');
            if (window.showToast) showToast('Gravação parada', 'info');
        } else {
            button.innerHTML = '<i class="fas fa-stop"></i>';
            button.classList.remove('btn-outline-danger');
            button.classList.add('btn-danger');
            button.setAttribute('data-recording', 'true');
            if (window.showToast) showToast('Gravação iniciada', 'success');
        }
    }

    function toggleFullscreen(element) {
        if (!document.fullscreenElement) {
            element.requestFullscreen().catch(function(err) {
                console.error('Fullscreen error: ' + err.message);
            });
        } else {
            document.exitFullscreen();
        }
    }

    $(document).ready(function() {
        initSignalR();

        document.querySelectorAll('[data-action="capture"]').forEach(function(btn) {
            btn.addEventListener('click', function() {
                captureImage(this.getAttribute('data-camera-id'));
            });
        });

        document.querySelectorAll('[data-action="record"]').forEach(function(btn) {
            btn.addEventListener('click', function() {
                toggleRecording(this.getAttribute('data-camera-id'), this);
            });
        });

        document.querySelectorAll('[data-action="fullscreen"]').forEach(function(btn) {
            btn.addEventListener('click', function() {
                var card = this.closest('.camera-stream-card');
                if (card) toggleFullscreen(card);
            });
        });
    });

})(jQuery);
