(function () {
    window.QuillFunctions = {
        createQuill: function (quillElement) {
            var options = {
                debug: 'info',
                modules: {
                    toolbar: '#toolbar'
                },
                placeholder: 'Compose an epic...',
                readOnly: false,
                theme: 'snow'
            };
            // set quill at the object we can call
            // methods on later
            new Quill(quillElement, options); // test!!

            // test!!
            //var editor = new Quill(quillElement, options);  //divEditorElement
            //var delta = editor.getContents();
            // test!!
        }

        ,
        getQuillContent: function (quillControl) {
            return JSON.stringify(quillControl.__quill.getContents());
        },
        getQuillText: function (quillControl) {
            var options = {
                placeholder: 'Waiting for your precious content',
                readOnly: false,
                theme: 'snow'
            };

            var editor = new Quill('#quillEditor', options);

            //  var editor = new Quill('#divEditorElement', options);   //divEditorElement

            var receiveeditor = new Quill('#justReceive', options);
            //receiveeditor.setContents([
            //    { insert: 'Hello ' },
            //    { insert: 'World!', attributes: { bold: true } },
            //    { insert: '\n' },
            //]);

            //receiveeditor.setContents([
            //{ "insert": "AAAAA\nAAA\n" },
            //{ "attributes": { "table": "1" }, "insert": "\n\n\n" },
            //{ "attributes": { "table": "2" }, "insert": "\n\n\n" },
            //{ "attributes": { "table": "3" }, "insert": "\n\n\n" },
            //{ "insert": "\nBBBBB\n\n\nBBBB\n" }
            //]);

            //editor.setContents(
            //    [{ "insert": "AAAAAA\naaa" }, { "attributes": { "table": "1" }, "insert": "\n\n\n\n" }, { "attributes": { "table": "2" }, "insert": "\n" }, { "insert": "bbb" }, { "attributes": { "table": "2" }, "insert": "\n\n\n" }, { "attributes": { "table": "3" }, "insert": "\n\n" }, { "insert": "ccc" }, { "attributes": { "table": "3" }, "insert": "\n\n" }, { "attributes": { "table": "4" }, "insert": "\n\n\n" }, { "insert": "ddd" }, { "attributes": { "table": "4" }, "insert": "\n" }, { "attributes": { "table": "5" }, "insert": "\n\n" }, { "insert": "eeee" }, { "attributes": { "table": "5" }, "insert": "\n\n" }, { "insert": "BBBBBBBBBB\n" }]);


            //receiveeditor.setContents(
            //  [{ "insert": "AAAAAA\naaa" }, { "attributes": { "table": "1" }, "insert": "\n\n\n\n" }, { "attributes": { "table": "2" }, "insert": "\n" }, { "insert": "bbb" }, { "attributes": { "table": "2" }, "insert": "\n\n\n" }, { "attributes": { "table": "3" }, "insert": "\n\n" }, { "insert": "ccc" }, { "attributes": { "table": "3" }, "insert": "\n\n" }, { "attributes": { "table": "4" }, "insert": "\n\n\n" }, { "insert": "ddd" }, { "attributes": { "table": "4" }, "insert": "\n" }, { "attributes": { "table": "5" }, "insert": "\n\n" }, { "insert": "eeee" }, { "attributes": { "table": "5" }, "insert": "\n\n" }, { "insert": "BBBBBBBBBB\n" }]);



            var preciousContent = document.getElementById('myPrecious');
            var justTextContent = document.getElementById('justText');
            var justHtmlContent = document.getElementById('justHtml');

            //    var justReceiveContent = document.getElementById('justReceive');

            editor.on('text-change', function () {
                var delta = editor.getContents();
                var text = editor.getText();
                var justHtml = editor.root.innerHTML;

                //var test1 = displayeditor.setContents();

                preciousContent.innerHTML = JSON.stringify(delta);
                justTextContent.innerHTML = text;
                justHtmlContent.innerHTML = justHtml;

                //text.slice(7, text.length - 1);
                //var realdelta = JSON.stringify(delta).slice(7, JSON.stringify(delta).length -1);

                //receiveeditor.setContents(
                //  [{ "insert": "AAAAAA\naaa" }, { "attributes": { "table": "1" }, "insert": "\n\n\n\n" }, { "attributes": { "table": "2" }, "insert": "\n" }, { "insert": "bbb" }, { "attributes": { "table": "2" }, "insert": "\n\n\n" }, { "attributes": { "table": "3" }, "insert": "\n\n" }, { "insert": "ccc" }, { "attributes": { "table": "3" }, "insert": "\n\n" }, { "attributes": { "table": "4" }, "insert": "\n\n\n" }, { "insert": "ddd" }, { "attributes": { "table": "4" }, "insert": "\n" }, { "attributes": { "table": "5" }, "insert": "\n\n" }, { "insert": "eeee" }, { "attributes": { "table": "5" }, "insert": "\n\n" }, { "insert": "BBBBBBBBBB\n" }]);

                //var realdelta = '[{ "insert": "AAAAAA\naaa" }, { "attributes": { "table": "1" }, "insert": "\n\n\n\n" }, { "attributes": { "table": "2" }, "insert": "\n" }, { "insert": "bbb" }, { "attributes": { "table": "2" }, "insert": "\n\n\n" }, { "attributes": { "table": "3" }, "insert": "\n\n" }, { "insert": "ccc" }, { "attributes": { "table": "3" }, "insert": "\n\n" }, { "attributes": { "table": "4" }, "insert": "\n\n\n" }, { "insert": "ddd" }, { "attributes": { "table": "4" }, "insert": "\n" }, { "attributes": { "table": "5" }, "insert": "\n\n" }, { "insert": "eeee" }, { "attributes": { "table": "5" }, "insert": "\n\n" }, { "insert": "BBBBBBBBBB\n" }]';
                // receiveeditor.setContents(JSON.parse(realdelta));

                //  receiveeditor.setContents(JSON.stringify(delta).slice(7, JSON.stringify(delta).length - 1));
                //      justReceiveContent.innerHTML = setContents(JSON.stringify(delta), 'api');     //JSON.stringify(delta);

                //justReceiveContent.setContents([
                //    { insert: 'Hello ' },
                //    { insert: 'World!', attributes: { bold: true } },
                //    { insert: '\n' },
                //]);

                //testContent.innerHTML = JSON.stringify(test1);

                ///////////////////////


                //   receiveeditor.setContents(delta,'api');  // it works!
                //  receiveeditor.setContents({ "ops": [{ "insert": "a\n" }] });  // itworks!

                //var realdelta = { "ops": [{ "insert": "AAAAA\ncccc\nCCCC" }, { "attributes": { "table": "1" }, "insert": "\n\n\n\n" }, { "attributes": { "table": "2" }, "insert": "\n" }, { "insert": "DDDD" }, { "attributes": { "table": "2" }, "insert": "\n\n\n" }, { "attributes": { "table": "3" }, "insert": "\n\n" }, { "insert": "EEEE" }, { "attributes": { "table": "3" }, "insert": "\n\n" }, { "attributes": { "table": "4" }, "insert": "\n\n\n" }, { "insert": "FFFF" }, { "attributes": { "table": "4" }, "insert": "\n" }, { "attributes": { "table": "5" }, "insert": "\n\n" }, { "insert": "GGGG" }, { "attributes": { "table": "5" }, "insert": "\n\n" }, { "attributes": { "table": "6" }, "insert": "\n\n\n\n" }, { "attributes": { "table": "7" }, "insert": "\n\n\n\n" }, { "insert": "ddddd\n\n\nBBBBB\n" }] }
                //receiveeditor.setContents(realdelta, 'api');   // it works!

                var realdelta = JSON.parse(JSON.stringify(delta));
                receiveeditor.setContents(realdelta, 'api');   // it works!



            });


        },
        getQuillHTML: function (quillControl) {
            return quillControl.__quill.root.innerHTML;
        }
        ,
        loadQuillContent: function (quillControl, quillContent) {
            content = JSON.parse(quillContent);
            return quillControl.__quill.setContents(content, 'api');
        },

    };
})();