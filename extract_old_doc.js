const WordExtractor = require('word-extractor');
const extractor = new WordExtractor();

const filePath = '/vercel/sandbox/uploads/قواعد_البيانات_الموزعة_Distributed_Data_Base.doc';

extractor.extract(filePath)
    .then(doc => {
        console.log(doc.getBody());
    })
    .catch(err => {
        console.error('Error:', err);
    });
