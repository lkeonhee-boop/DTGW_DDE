SessionUpdater = (function () {
    var clientMovedSinceLastTimeout = false;
    var keepSessionAliveUrl = null;
    var timeout = 60000;
    //var timeout = 15000; // 15 seconds

    function setupSessionUpdater(actionUrl, controller, view) {
        keepSessionAliveUrl = actionUrl;
        listenForChanges();
        checkToKeepSessionAlive(controller, view);
    }

    function listenForChanges() {
        $("body").on("mousemove keydown", function () {
            clientMovedSinceLastTimeout = true;
        });
    }

    function checkToKeepSessionAlive(controller, view) {
        setTimeout(function () { keepSessionAlive(controller, view); }, timeout);
    }

    function keepSessionAlive(controller, view) {

        if (!clientMovedSinceLastTimeout && keepSessionAliveUrl != null) {
            $.ajax({
                type: "POST",
                url: keepSessionAliveUrl,
                success: function (data) {
                    if (data == "success") {
                        clientMovedSinceLastTimeout = false;
                        listenForChanges();
                        checkToKeepSessionAlive();
                    } else {
                        window.location.href = "/Account/Login";
                    }
                },
                error: function (data) {
                    window.location.href = "/Account/Login";
                }
            });
        }
        else {
            clientMovedSinceLastTimeout = false;
            listenForChanges();
            checkToKeepSessionAlive();
        }
    }

    return {
        Setup: setupSessionUpdater
    };

})();