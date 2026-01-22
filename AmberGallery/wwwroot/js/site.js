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
            highResContainer.classList.add("highresimage");
            highResContainer.appendChild(hi);
            document.body.appendChild(highResContainer);

            highResContainer.appendChild(document.createElement("div")).classList.add("close-button");
            // Add this to close div: <i class="fa-solid fa-xmark"></i>
            highResContainer.querySelector(".close-button").addEventListener("click", () => {
                closeHandler();
            });
            
            highResContainer.querySelector(".close-button").innerHTML = '<i class="fa-solid fa-xmark"></i>';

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
                highResContainer.querySelector(".close-button").removeEventListener("click", closeHandler);
                if (highResContainer.parentNode) highResContainer.parentNode.removeChild(highResContainer);
            };
        });
	});
});
