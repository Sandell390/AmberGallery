// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll(".image").forEach(img => {

        let highResOpen = false;

        img.addEventListener("click", () => {
            if (highResOpen) return;

            const hi = new Image();
            hi.src = img.dataset.highres;

            const highResContainer = document.createElement("div");
            highResContainer.classList.add("highrescontainer");
            highResContainer.appendChild(hi);
            document.body.appendChild(highResContainer);

            const prevImageHandler = () => {
                

                document.querySelectorAll(".image,.videocontainer").forEach(otherImg => {
                    if (otherImg.dataset.highres === img.dataset.prev) {
                        closeHandler();
                        otherImg.click();
                    }
				});
            }

            const nextImageHandler = () => {
                document.querySelectorAll(".image,.videocontainer").forEach(otherImg => {
                    if (otherImg.dataset.highres === img.dataset.next) {
						console.log("Found next image, closing current and opening next");
						closeHandler();
                        otherImg.click();
                    }
                });
			}

            if (img.dataset.prev != "")
            {
                highResContainer.appendChild(document.createElement("div")).classList.add("prev-button");
                highResContainer.querySelector(".prev-button").innerHTML = '<i class="fa-solid fa-angle-left"></i>';

                highResContainer.querySelector(".prev-button").addEventListener("click", () => {
					prevImageHandler();
                });
            }

            if (img.dataset.next != "")
            {
                highResContainer.appendChild(document.createElement("div")).classList.add("next-button");
                highResContainer.querySelector(".next-button").innerHTML = '<i class="fa-solid fa-angle-right"></i>';

                highResContainer.querySelector(".next-button").addEventListener("click", () => {
                    nextImageHandler();
				});
            }   



            highResContainer.classList.add("closedown");
            // Add this to close div: <i class="fa-solid fa-xmark"></i>
            highResContainer.addEventListener("click", () => {
                closeHandler();
            });
            
            //highResContainer.querySelector(".close-button").innerHTML = '<i class="fa-solid fa-xmark"></i>';

            highResOpen = true;

            // Close logic (clears src and removes container)
            const closeHandler = () => {
                try {
                    // If hi.src was created via URL.createObjectURL(blob) revoke it here:
                    if (hi.src && hi.src.startsWith("blob:") && URL.revokeObjectURL) {
                        try { URL.revokeObjectURL(hi.src); } catch (e) { /* ignore */ }
                    }
                    // Clear src to help release memory
                    hi.src = "";
                } catch (e) { /* ignore */ }

                // Remove handlers & element
                hi.onload = null;
                highResContainer.removeEventListener("click", closeHandler);
                highResContainer.querySelector(".prev-button")?.removeEventListener("click", prevImageHandler);
				highResContainer.querySelector(".next-button")?.removeEventListener("click", nextImageHandler);
                if (highResContainer.parentNode) highResContainer.parentNode.removeChild(highResContainer);
                highResOpen = false;
            };
        });


    });

    document.querySelectorAll(".videocontainer").forEach(video => {

        let highresvideoOpen = false;

        video.addEventListener("click", () => {
            if (highresvideoOpen) return;

            const hivideo = document.createElement('video');
            hivideo.src = video.dataset.highres;

            hivideo.preload = "auto";
            hivideo.controls = true;
            hivideo.classList.add("highresvideo");
            hivideo.classList.add("video-js");

            const highresvideoContainer = document.createElement("div");
            highresvideoContainer.classList.add("highrescontainer");
            highresvideoContainer.appendChild(hivideo);
            document.body.appendChild(highresvideoContainer);

            const prevImageHandler = () => {


                document.querySelectorAll(".image,.videocontainer").forEach(otherImg => {
                    if (otherImg.dataset.highres === video.dataset.prev) {
                        closeHandler();
                        otherImg.click();
                    }
                });
            }

            const nextImageHandler = () => {
                document.querySelectorAll(".image,.videocontainer").forEach(otherImg => {
                    if (otherImg.dataset.highres === video.dataset.next) {
                        console.log("Found next image, closing current and opening next");
                        closeHandler();
                        otherImg.click();
                    }
                });
            }

            if (video.dataset.prev != "") {
                highresvideoContainer.appendChild(document.createElement("div")).classList.add("prev-button");
                highresvideoContainer.querySelector(".prev-button").innerHTML = '<i class="fa-solid fa-angle-left"></i>';

                highresvideoContainer.querySelector(".prev-button").addEventListener("click", () => {
                    prevImageHandler();
                });
            }

            if (video.dataset.next != "") {
                highresvideoContainer.appendChild(document.createElement("div")).classList.add("next-button");
                highresvideoContainer.querySelector(".next-button").innerHTML = '<i class="fa-solid fa-angle-right"></i>';

                highresvideoContainer.querySelector(".next-button").addEventListener("click", () => {
                    nextImageHandler();
                });
            }  

            highresvideoContainer.classList.add("closedown");
            highresvideoContainer.addEventListener("click", () => {
                closeHandler();
            });
            
            //highresvideoContainer.querySelector(".close-button").innerHTML = '<i class="fa-solid fa-xmark"></i>';
            highresvideoOpen = true;

            // Close logic (clears src and removes container)
            const closeHandler = () => {
                try {
                    // If hivideo.src was created via URL.createObjectURL(blob) revoke it here:
                    if (hivideo.src && hivideo.src.startsWith("blob:") && URL.revokeObjectURL) {
                        try { URL.revokeObjectURL(hivideo.src); } catch (e) { /* ignore */ }
                    }
                    // Clear src to help release memory
                    hivideo.src = "";
                } catch (e) { /* ignore */ }
                // Remove handlers & element
                hivideo.onload = null;
                highresvideoContainer.querySelector(".prev-button")?.removeEventListener("click", prevImageHandler);
                highresvideoContainer.querySelector(".next-button")?.removeEventListener("click", nextImageHandler);
                highresvideoContainer.removeEventListener("click", closeHandler);
                if (highresvideoContainer.parentNode) highresvideoContainer.parentNode.removeChild(highresvideoContainer);
                highresvideoOpen = false;
            };



        });

    });
});
