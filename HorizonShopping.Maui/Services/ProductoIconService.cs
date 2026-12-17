using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace HorizonShopping.Maui.Services;

public static class ProductoIconService
{
    private static readonly Dictionary<string, string> Iconos = new()
    {
        // Frutas
        { "manzana", "icon_manzana.svg" },
        { "pera", "icon_pera.svg" },
        { "albaricoque", "icon_albaricoque.svg" },
        { "arándano", "icon_arandanos.svg" },
        { "arándanos", "icon_arandanos.svg" },
        { "cereza", "icon_cereza.svg" },
        { "fresa", "icon_fresa.svg" },
        { "kiwi", "icon_kiwi.svg" },
        { "lima", "icon_lima.svg" },
        { "limón", "icon_limon.svg" },
        { "limon", "icon_limon.svg" },
        { "mango", "icon_mango.svg" },
        { "melón", "icon_melon.svg" },
        { "melon", "icon_melon.svg" },
        { "naranja", "icon_naranja.svg" },
        { "piña", "icon_pinya.svg" },
        { "platano", "icon_platano.svg" },
        { "plátano", "icon_platano.svg" },
        { "sandía", "icon_sandia.svg" },
        { "sandia", "icon_sandia.svg" },
        { "uva", "icon_uva.svg" },

        // Verduras y hortalizas
        { "aguacate", "icon_aguacate.svg" },
        { "brócoli", "icon_broccoli.svg" },
        { "brocoli", "icon_broccoli.svg" },
        { "cebolla", "icon_cebolla.svg" },
        { "champiñón", "icon_champi.svg" },
        { "champinon", "icon_champi.svg" },
        { "champi", "icon_champi.svg" },
        { "lechuga", "icon_lechuga.svg" },
        { "maíz", "icon_maiz.svg" },
        { "maiz", "icon_maiz.svg" },
        { "oliva", "icon_oliva.svg" },
        { "aceituna", "icon_oliva.svg" },
        { "patata", "icon_patata.svg" },
        { "pimiento", "icon_pimiento.svg" },
        { "tomate", "icon_tomate.svg" },
        { "zanahoria", "icon_zanahoria.svg" },
        { "judía", "icon_judia.svg" },
        { "judia", "icon_judia.svg" },
        { "ñora" , "icon_nyora.svg" },

        // Lácteos
        { "leche", "icon_leche.svg" },
        { "yogur", "icon_leche.svg" },
        { "yogurt", "icon_leche.svg" },
        { "queso", "icon_queso.svg" },
        { "mahonesa", "icon_mahonesa.svg" },
        { "mayonesa", "icon_mahonesa.svg" },


        // Panadería y cereales
        { "pan", "icon_pan.svg" },
        { "barra", "icon_pan.svg" },
        { "baguette", "icon_pan.svg" },
        { "tostada", "icon_tostadas.svg" },
        { "tostadas", "icon_tostadas.svg" },
        { "galleta", "icon_galleta.svg" },
        { "galletas", "icon_galleta.svg" },
        { "bollería", "icon_bolleria.svg" },
        { "bolleria", "icon_bolleria.svg" },
        { "donut", "icon_donuts.svg" },
        { "donuts", "icon_donuts.svg" },

        // Pasta y arroz
        { "espagueti", "icon_espagueti_macarrone_pasta.svg" },
        { "espaguetis", "icon_espagueti_macarrone_pasta.svg" },
        { "macarrón", "icon_espagueti_macarrone_pasta.svg" },
        { "macarron", "icon_espagueti_macarrone_pasta.svg" },
        { "macarrones", "icon_espagueti_macarrone_pasta.svg" },        
        { "arroz", "icon_arroz.svg" },

        // Carne
        { "carne", "icon_carne.svg" },
        { "pollo", "icon_pollo.svg" },
        { "ternera", "icon_ternera.svg" },
        { "hamburguesa", "icon_hamburguesa.svg" },
        { "perrito", "icon_perrito.svg" },
        { "salchicha", "icon_perrito.svg" },        

        // Pescado y marisco
        { "pescado", "icon_marisco.svg" },
        { "marisco", "icon_marisco.svg" },
        { "gamba", "icon_gamba.svg" },
        { "gambas", "icon_gamba.svg" },
        { "gambón", "icon_gambon.svg" },
        { "gambon", "icon_gambon.svg" },
        { "cigala", "icon_cigala.svg" },
        { "pulpo", "icon_pulpo.svg" },
        { "almeja", "icon_almeja.svg" },
        { "salmón", "icon_marisco.svg" },
        { "salmon", "icon_marisco.svg" },
        { "atún", "icon_marisco.svg" },
        { "atun", "icon_marisco.svg" },

        // Dulces y snacks
        { "chocolate", "icon_choco.svg" },
        { "choco", "icon_choco.svg" },
        { "chuche", "icon_chuche.svg" },
        { "chuches", "icon_chuche.svg" },
        { "palomita", "icon_palomitas.svg" },
        { "palomitas", "icon_palomitas.svg" },
        { "helado", "icon_helado.svg" },
        { "tarta", "icon_tarta.svg" },
        { "burrito", "icon_burrito.svg" },
        { "empanadilla", "icon_empanadilla.svg" },
        { "pizza", "icon_pizza.svg" },
        { "sushi", "icon_sushi.svg" },
        { "ensalada", "icon_ensalada.svg" },     

        // Bebidas
        { "agua", "icon_agua.svg" },
        { "cerveza", "icon_cerveza.svg" },
        { "fanta", "icon_fanta.svg" },
        { "refresco", "icon_refresco.svg" },
        { "zumo", "icon_zumo.svg" },
        { "vino", "icon_vino.svg" },
        { "champagne", "icon_bebida_fiesta_champagne.svg" },
        { "cava", "icon_bebida_fiesta_champagne.svg" },
        { "café", "icon_bebida.svg" },
        { "cafe", "icon_bebida.svg" },
        { "té", "icon_tee.svg" },
        { "te", "icon_tee.svg" },
        { "infusión", "icon_infusion.svg" },
        { "infusion", "icon_infusion.svg" },

        // Conservas / alimentos varios
        { "cacahuete", "icon_cacahuete_frutos_secos.svg" },
        { "cacahuetes", "icon_cacahuete_frutos_secos.svg" },
        { "avellana", "icon_avellana.svg" },
        { "avellanas", "icon_avellana.svg" },
        { "frutos secos", "icon_cacahuete_frutos_secos.svg" },
        { "sal", "icon_sal.svg" },
        { "pimienta", "icon_pimienta.svg" },

        // Comida preparada
        { "bacon", "icon_bacon.svg" },
        { "bocadillo", "icon_sandwitch.svg" },
        { "sándwich", "icon_sandwitch.svg" },
        { "sandwich", "icon_sandwitch.svg" },
        { "pincho", "icon_pinchito.svg" },
        { "pinchito", "icon_pinchito.svg" },

        // Cocina y hogar
        { "plato", "icon_plato.svg" },
        { "platos", "icon_platos.svg" },
        { "cubierto", "icon_cubierto.svg" },
        { "cubiertos", "icon_cubierto.svg" },
        { "cuchillo", "icon_cuchillo.svg" },
        { "sartén", "icon_sarten.svg" },
        { "sarten", "icon_sarten.svg" },

        // Farmacia
        { "farmacia", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg.svg" },
        { "medicina", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg.svg" },
        { "medicamento", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg.svg" },
        { "medicamentos", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg.svg" },

        // Otras cosas
        { "cigarro", "icon_cigarro_tabaco.svg" },
        { "tabaco", "icon_cigarro_tabaco.svg" },
        { "cuchilla", "icon_cuchilla_afeitar_depilar.svg" },
        { "afeitar", "icon_cuchilla_afeitar_depilar.svg" },
        { "depilar", "icon_cuchilla_afeitar_depilar.svg" },
        { "guantes", "icon_guantes.svg" },
        { "pastilla", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },
        { "ibuprofeno", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },
        { "paracetamol", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },
        { "medicacion", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },        
        { "medicación", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },
        { "suavizante", "icon_suavizante_champu_gel_jabon.svg" },
        { "champu", "icon_suavizante_champu_gel_jabon.svg" },
        { "gel", "icon_suavizante_champu_gel_jabon.svg" },
        { "jabon", "icon_suavizante_champu_gel_jabon.svg" },
        { "papel", "icon_papel.svg" },
        { "gasas", "icon_papel.svg" },
        { "tijera", "icon_tijera.svg" },
        { "pasta de dientes", "icon_pasta_dientes_cepillo.svg" },
        { "dentífrico", "icon_pasta_dientes_cepillo.svg" },
        { "dentifrico", "icon_pasta_dientes_cepillo.svg" },
        { "dientes", "icon_pasta_dientes_cepillo.svg" },
        { "cepillo dental", "icon_pasta_dientes_cepillo.svg" },
        { "cepillo de dientes", "icon_pasta_dientes_cepillo.svg" },
        { "cepillo", "icon_pasta_dientes_cepillo.svg" },
        { "servilletas" , "icon_servis.svg" },
        { "llaves" , "icon_llaves.svg" },
        { "vaso" , "icon_vaso.svg" },

    };


    private static readonly Dictionary<string,string> Alias = new()
{
    // =====================================================
    // FRUTAS Y VERDURAS
    // =====================================================

    { "manzanas", "icon_manzana.svg" },
    { "peras", "icon_pera.svg" },
    { "melocoton", "icon_mango.svg" },
    { "melocotones", "icon_mango.svg" },
    { "nectarina", "icon_mango.svg" },
    { "nectarinas", "icon_mango.svg" },
    { "ciruela", "icon_cereza.svg" },
    { "ciruelas", "icon_cereza.svg" },
    { "frambuesa", "icon_fresa.svg" },
    { "frambuesas", "icon_fresa.svg" },
    { "moras", "icon_arandanos.svg" },
    { "granada", "icon_arandanos.svg" },
    { "granadas", "icon_arandanos.svg" },
    { "papaya", "icon_mango.svg" },
    { "papayas", "icon_mango.svg" },
    { "mandarina", "icon_naranja.svg" },
    { "mandarinas", "icon_naranja.svg" },
    { "pomelo", "icon_naranja.svg" },
    { "pomelos", "icon_naranja.svg" },
    { "coco", "icon_coco.svg" },
    { "cocos", "icon_coco.svg" },

    { "berenjena", "icon_berengena.svg" },
    { "berenjenas", "icon_berengena.svg" },
    { "calabacin", "icon_berengena.svg" },
    { "calabacines", "icon_berengena.svg" },
    { "calabaza", "icon_berengena.svg" },
    { "calabazas", "icon_berengena.svg" },
    { "pepino", "icon_ensalada.svg" },
    { "pepinos", "icon_ensalada.svg" },
    { "esparragos", "icon_judia.svg" },
    { "alcachofa", "icon_judia.svg" },
    { "alcachofas", "icon_judia.svg" },
    { "apio", "icon_judia.svg" },
    { "rabanos", "icon_judia.svg" },
    { "remolacha", "icon_judia.svg" },
    { "espinacas", "icon_lechuga.svg" },
    { "acelgas", "icon_lechuga.svg" },
    { "repollo", "icon_lechuga.svg" },
    { "col", "icon_lechuga.svg" },
    { "coliflor", "icon_broccoli.svg" },
    { "coles de bruselas", "icon_broccoli.svg" },
    { "boniato", "icon_patata.svg" },
    { "boniatos", "icon_patata.svg" },
    { "batata", "icon_patata.svg" },
    { "batatas", "icon_patata.svg" },
    { "puerro", "icon_cebolla.svg" },
    { "puerros", "icon_cebolla.svg" },
    { "ajos", "icon_cebolla.svg" },
    { "ajo", "icon_cebolla.svg" },
    { "verduras", "icon_ensalada.svg" },
    { "hortalizas", "icon_ensalada.svg" },

    // =====================================================
    // HUEVOS Y LÁCTEOS
    // =====================================================

    { "huevo", "icon_huevo.svg" },
    { "huevos", "icon_huevo.svg" },
    { "huevos camperos", "icon_huevo.svg" },
    { "huevos ecologicos", "icon_huevo.svg" },
    { "clara de huevo", "icon_huevo.svg" },
    { "yemas", "icon_huevo.svg" },
    { "nata", "icon_leche.svg" },
    { "leche entera", "icon_leche.svg" },
    { "leche semidesnatada", "icon_leche.svg" },
    { "leche desnatada", "icon_leche.svg" },
    { "leche sin lactosa", "icon_leche.svg" },
    { "leche de soja", "icon_leche.svg" },
    { "leche de avena", "icon_leche.svg" },
    { "leche de almendras", "icon_leche.svg" },
    { "batido", "icon_leche.svg" },
    { "batidos", "icon_leche.svg" },
    { "quesitos", "icon_queso.svg" },
    { "queso rallado", "icon_queso.svg" },
    { "queso fresco", "icon_queso.svg" },
    { "queso curado", "icon_queso.svg" },
    { "queso en lonchas", "icon_queso.svg" },
    { "mantequilla", "icon_leche.svg" },
    { "margarina", "icon_leche.svg" },
    { "kefir", "icon_leche.svg" },
    { "cuajada", "icon_leche.svg" },
    { "flan", "icon_leche.svg" },
    { "natillas", "icon_leche.svg" },
    { "arroz con leche", "icon_leche.svg" },

    // =====================================================
    // PANADERÍA, CEREALES Y HARINAS
    // =====================================================

    { "pan de molde", "icon_pan.svg" },
    { "pan integral", "icon_pan.svg" },
    { "pan tostado", "icon_tostadas.svg" },
    { "pan rallado", "icon_pan.svg" },
    { "panecillos", "icon_pan.svg" },
    { "molletes", "icon_pan.svg" },
    { "chapata", "icon_pan.svg" },
    { "picos", "icon_pan.svg" },
    { "colines", "icon_pan.svg" },
    { "crackers", "icon_galleta.svg" },
    { "bizcocho", "icon_bolleria.svg" },
    { "bizcochos", "icon_bolleria.svg" },
    { "magdalena", "icon_bolleria.svg" },
    { "magdalenas", "icon_bolleria.svg" },
    { "croissant", "icon_bolleria.svg" },
    { "croissants", "icon_bolleria.svg" },
    { "ensaimada", "icon_bolleria.svg" },
    { "churros", "icon_bolleria.svg" },
    { "donettes", "icon_donuts.svg" },
    { "cereales", "icon_arroz.svg" },
    { "avena", "icon_arroz.svg" },
    { "copos de avena", "icon_arroz.svg" },
    { "harina", "icon_arroz.svg" },
    { "maicena", "icon_arroz.svg" },
    { "levadura", "icon_pan.svg" },
    { "levadura royal", "icon_pan.svg" },
    { "semola", "icon_arroz.svg" },
    { "quinoa", "icon_arroz.svg" },
    { "cuscus", "icon_arroz.svg" },

    // =====================================================
    // PASTA, LEGUMBRES Y CONSERVAS
    // =====================================================

    { "pasta", "icon_espagueti_macarrone_pasta.svg" },
    { "espirales", "icon_espagueti_macarrone_pasta.svg" },
    { "lazos", "icon_espagueti_macarrone_pasta.svg" },
    { "tallarines", "icon_espagueti_macarrone_pasta.svg" },
    { "fideos", "icon_espagueti_macarrone_pasta.svg" },
    { "raviolis", "icon_espagueti_macarrone_pasta.svg" },
    { "tortellini", "icon_espagueti_macarrone_pasta.svg" },
    { "lasana", "icon_espagueti_macarrone_pasta.svg" },
    { "pure de patatas", "icon_patata.svg" },

    { "garbanzo", "icon_arroz.svg" },
    { "garbanzos", "icon_arroz.svg" },
    { "lenteja", "icon_arroz.svg" },
    { "lentejas", "icon_arroz.svg" },
    { "alubia", "icon_arroz.svg" },
    { "alubias", "icon_arroz.svg" },
    { "judiones", "icon_arroz.svg" },
    { "habas", "icon_judia.svg" },
    { "guisantes", "icon_judia.svg" },
    { "soja", "icon_arroz.svg" },

    { "atun en lata", "icon_marisco.svg" },
    { "sardinas", "icon_marisco.svg" },
    { "caballa", "icon_marisco.svg" },
    { "mejillones", "icon_marisco.svg" },
    { "berberechos", "icon_marisco.svg" },
    { "anchoas", "icon_marisco.svg" },
    { "conservas", "icon_product.svg" },
    { "esparragos en conserva", "icon_judia.svg" },
    { "maiz dulce", "icon_maiz.svg" },
    { "tomate frito", "icon_tomate.svg" },
    { "tomate triturado", "icon_tomate.svg" },
    { "tomate natural", "icon_tomate.svg" },
    { "aceite", "icon_oliva.svg" },
    { "aceite de oliva", "icon_oliva.svg" },
    { "aceite de girasol", "icon_oliva.svg" },
    { "vinagre", "icon_vino.svg" },
    { "vinagre de manzana", "icon_vino.svg" },

    // =====================================================
    // CARNICERÍA Y CHARCUTERÍA
    // =====================================================

    { "jamon", "icon_carne.svg" },
    { "jamon serrano", "icon_carne.svg" },
    { "jamon iberico", "icon_carne.svg" },
    { "jamon york", "icon_carne.svg" },
    { "jamon cocido", "icon_carne.svg" },
    { "pavo", "icon_carne.svg" },
    { "pavo en lonchas", "icon_carne.svg" },
    { "pechuga de pavo", "icon_carne.svg" },
    { "chorizo", "icon_carne.svg" },
    { "salchichon", "icon_carne.svg" },
    { "fuet", "icon_carne.svg" },
    { "mortadela", "icon_carne.svg" },
    { "longaniza", "icon_carne.svg" },
    { "lomo", "icon_carne.svg" },
    { "lomo embuchado", "icon_carne.svg" },
    { "costillas", "icon_carne.svg" },
    { "chuletas", "icon_carne.svg" },
    { "solomillo", "icon_carne.svg" },
    { "filetes", "icon_carne.svg" },
    { "carne picada", "icon_carne.svg" },
    { "salchichas", "icon_perrito.svg" },
    { "frankfurt", "icon_perrito.svg" },
    { "chistorra", "icon_carne.svg" },
    { "morcilla", "icon_carne.svg" },
    { "panceta", "icon_bacon.svg" },
    { "beicon", "icon_bacon.svg" },
    { "albóndigas", "icon_carne.svg" },
    { "albondigas", "icon_carne.svg" },
    { "cordero", "icon_carne.svg" },
    { "conejo", "icon_carne.svg" },
    { "pavo entero", "icon_carne.svg" },
    { "pollo entero", "icon_pollo.svg" },
    { "alitas de pollo", "icon_pollo.svg" },
    { "muslos de pollo", "icon_pollo.svg" },
    { "pechuga de pollo", "icon_pollo.svg" },

    // =====================================================
    // PESCADO Y MARISCO
    // =====================================================

    { "merluza", "icon_marisco.svg" },
    { "bacalao", "icon_marisco.svg" },
    { "dorada", "icon_marisco.svg" },
    { "lubina", "icon_marisco.svg" },
    { "trucha", "icon_marisco.svg" },
    { "boquerones", "icon_marisco.svg" },
    { "calamares", "icon_marisco.svg" },
    { "sepia", "icon_marisco.svg" },
    { "chipirones", "icon_marisco.svg" },
    { "langostinos", "icon_gamba.svg" },
    { "gambones", "icon_gambon.svg" },
    { "mejillon", "icon_marisco.svg" },
    { "surimi", "icon_marisco.svg" },
    { "palitos de cangrejo", "icon_marisco.svg" },
    { "sucedaneo de cangrejo", "icon_marisco.svg" },
    { "conchas", "icon_marisco.svg" },

    // =====================================================
    // COMIDA PREPARADA Y CONGELADOS
    // =====================================================

    { "croqueta", "icon_empanadilla.svg" },
    { "croquetas", "icon_empanadilla.svg" },
    { "san jacobo", "icon_empanadilla.svg" },
    { "san jacobos", "icon_empanadilla.svg" },
    { "nugget", "icon_pollo.svg" },
    { "nuggets", "icon_pollo.svg" },
    { "alitas congeladas", "icon_pollo.svg" },
    { "patatas fritas", "icon_patata_frita_conge.svg" },
    { "papas fritas", "icon_patata_frita_conge.svg" },
    { "patatas congeladas", "icon_patata_frita_conge.svg" },
    { "patatas prefritas", "icon_patata_frita_conge.svg" },
    { "patatas gajo", "icon_patata_frita_conge.svg" },
    { "patatas bravas", "icon_patata_frita_conge.svg" },
    { "aros de cebolla", "icon_cebolla.svg" },
    { "empanadillas congeladas", "icon_empanadilla.svg" },
    { "lasaña congelada", "icon_empanadilla.svg" },
    { "canalones", "icon_espagueti_macarrone_pasta.svg" },
    { "croquetas congeladas", "icon_empanadilla.svg" },
    { "helados", "icon_helado.svg" },
    { "hielo", "icon_hielo.svg" },
    { "cubitos de hielo", "icon_hielo.svg" },
    { "bolsa de hielo", "icon_hielo.svg" },

    // =====================================================
    // FRUTOS SECOS Y APERITIVOS
    // =====================================================

    { "almendras", "icon_cacahuete_frutos_secos.svg" },
    { "nueces", "icon_cacahuete_frutos_secos.svg" },
    { "pistachos", "icon_cacahuete_frutos_secos.svg" },
    { "anacardos", "icon_cacahuete_frutos_secos.svg" },
    { "avellanas tostadas", "icon_avellana.svg" },
    { "pipasa", "icon_cacahuete_frutos_secos.svg" },
    { "pipas", "icon_cacahuete_frutos_secos.svg" },
    { "kikos", "icon_cacahuete_frutos_secos.svg" },
    { "patatas chips", "icon_patata_frita_conge.svg" },
    { "doritos", "icon_patata_frita_conge.svg" },
    { "nachos", "icon_patata_frita_conge.svg" },
    { "ganchitos", "icon_patata_frita_conge.svg" },
    { "snacks", "icon_cacahuete_frutos_secos.svg" },
    { "aperitivos", "icon_cacahuete_frutos_secos.svg" },

    // =====================================================
    // BEBIDAS Y MARCAS
    // =====================================================

    { "coca cola", "icon_refresco.svg" },
    { "cocacola", "icon_refresco.svg" },
    { "coke", "icon_refresco.svg" },
    { "pepsi", "icon_refresco.svg" },
    { "kas", "icon_refresco.svg" },
    { "sprite", "icon_refresco.svg" },
    { "7 up", "icon_refresco.svg" },
    { "seven up", "icon_refresco.svg" },
    { "aquarius", "icon_refresco.svg" },
    { "powerade", "icon_refresco.svg" },
    { "nestea", "icon_refresco.svg" },
    { "lipton", "icon_refresco.svg" },
    { "tonica", "icon_refresco.svg" },
    { "schweppes", "icon_refresco.svg" },
    { "red bull", "icon_refresco.svg" },
    { "monster", "icon_refresco.svg" },
    { "burn", "icon_refresco.svg" },
    { "bebida energetica", "icon_refresco.svg" },
    { "bebida isotónica", "icon_refresco.svg" },
    { "bebida isotonica", "icon_refresco.svg" },
    { "gaseosa", "icon_refresco.svg" },
    { "casera", "icon_refresco.svg" },
    { "horchata", "icon_bebida.svg" },
    { "mosto", "icon_zumo.svg" },
    { "nectar", "icon_zumo.svg" },
    { "nectares", "icon_zumo.svg" },
    { "limonada", "icon_zumo.svg" },
    { "batido de chocolate", "icon_leche.svg" },
    { "nescafe", "icon_bebida.svg" },
    { "cafe soluble", "icon_bebida.svg" },
    { "cafe molido", "icon_bebida.svg" },
    { "cafe en grano", "icon_bebida.svg" },
    { "colacao", "icon_choco.svg" },
    { "cola cao", "icon_choco.svg" },
    { "nesquik", "icon_choco.svg" },
    { "cacao en polvo", "icon_choco.svg" },
    { "manzanilla", "icon_infusion.svg" },
    { "tila", "icon_infusion.svg" },
    { "poleo", "icon_infusion.svg" },
    { "rooibos", "icon_infusion.svg" },
    { "agua con gas", "icon_agua.svg" },
    { "agua mineral", "icon_agua.svg" },
    { "agua destilada", "icon_botella.svg" },
    { "botella de agua", "icon_agua.svg" },
    { "leche condensada", "icon_leche.svg" },
    { "cervezas", "icon_cerveza.svg" },
    { "vino blanco", "icon_vino.svg" },
    { "vino tinto", "icon_vino.svg" },
    { "vino rosado", "icon_vino.svg" },
    { "champan", "icon_bebida_fiesta_champagne.svg" },
    { "sidra", "icon_bebida_fiesta_champagne.svg" },

    // =====================================================
    // LIMPIEZA DEL HOGAR Y LAVANDERÍA
    // =====================================================

    { "detergente", "icon_suavizante_champu_gel_jabon.svg" },
    { "detergente ropa", "icon_suavizante_champu_gel_jabon.svg" },
    { "detergente lavadora", "icon_suavizante_champu_gel_jabon.svg" },
    { "detergente liquido", "icon_suavizante_champu_gel_jabon.svg" },
    { "detergente polvo", "icon_suavizante_champu_gel_jabon.svg" },
    { "capsulas lavadora", "icon_suavizante_champu_gel_jabon.svg" },
    { "pastillas lavavajillas", "icon_suavizante_champu_gel_jabon.svg" },
    { "lavavajillas", "icon_suavizante_champu_gel_jabon.svg" },
    { "lavaplatos", "icon_suavizante_champu_gel_jabon.svg" },
    { "fairy", "icon_suavizante_champu_gel_jabon.svg" },
    { "mistol", "icon_suavizante_champu_gel_jabon.svg" },
    { "finish", "icon_suavizante_champu_gel_jabon.svg" },
    { "somat", "icon_suavizante_champu_gel_jabon.svg" },
    { "ariel", "icon_suavizante_champu_gel_jabon.svg" },
    { "skip", "icon_suavizante_champu_gel_jabon.svg" },
    { "dixan", "icon_suavizante_champu_gel_jabon.svg" },
    { "colon", "icon_suavizante_champu_gel_jabon.svg" },
    { "wipp express", "icon_suavizante_champu_gel_jabon.svg" },
    { "don limpio", "icon_suavizante_champu_gel_jabon.svg" },
    { "kh7", "icon_suavizante_champu_gel_jabon.svg" },
    { "sanytol", "icon_suavizante_champu_gel_jabon.svg" },
    { "lejia", "icon_suavizante_champu_gel_jabon.svg" },
    { "amoniaco", "icon_suavizante_champu_gel_jabon.svg" },
    { "limpiador", "icon_suavizante_champu_gel_jabon.svg" },
    { "limpiacristales", "icon_suavizante_champu_gel_jabon.svg" },
    { "desengrasante", "icon_suavizante_champu_gel_jabon.svg" },
    { "fregasuelos", "icon_suavizante_champu_gel_jabon.svg" },
    { "limpiador multiusos", "icon_suavizante_champu_gel_jabon.svg" },
    { "abrillantador", "icon_suavizante_champu_gel_jabon.svg" },
    { "ambientador", "icon_suavizante_champu_gel_jabon.svg" },
    { "insecticida", "icon_suavizante_champu_gel_jabon.svg" },
    { "quitamanchas", "icon_suavizante_champu_gel_jabon.svg" },
    { "percarbonato", "icon_suavizante_champu_gel_jabon.svg" },
    { "bicarbonato", "icon_sal.svg" },
    { "desatascador", "icon_suavizante_champu_gel_jabon.svg" },
    { "estropajo", "icon_guantes.svg" },
    { "bayeta", "icon_papel.svg" },
    { "trapo", "icon_papel.svg" },
    { "trapos", "icon_papel.svg" },
    { "bolsas de basura", "icon_papel.svg" },
    { "bolsa basura", "icon_papel.svg" },
    { "papel de cocina", "icon_papel.svg" },
    { "papel higienico", "icon_papel.svg" },
    { "papel de baño", "icon_papel.svg" },
    { "rollos de cocina", "icon_papel.svg" },
    { "rollo de cocina", "icon_papel.svg" },
    { "servilleta", "icon_servis.svg" },
    { "servilletas", "icon_servis.svg" },
    { "pañuelos", "icon_papel.svg" },
    { "panuelos", "icon_papel.svg" },
    { "pañuelos de papel", "icon_papel.svg" },
    { "toallitas", "icon_papel.svg" },

    // =====================================================
    // HIGIENE PERSONAL Y COSMÉTICA
    // =====================================================

    { "champu anticaspa", "icon_suavizante_champu_gel_jabon.svg" },
    { "champu infantil", "icon_suavizante_champu_gel_jabon.svg" },
    { "acondicionador", "icon_suavizante_champu_gel_jabon.svg" },
    { "mascarilla pelo", "icon_suavizante_champu_gel_jabon.svg" },
    { "mascarilla cabello", "icon_suavizante_champu_gel_jabon.svg" },
    { "gel ducha", "icon_suavizante_champu_gel_jabon.svg" },
    { "gel de baño", "icon_suavizante_champu_gel_jabon.svg" },
    { "jabon de manos", "icon_suavizante_champu_gel_jabon.svg" },
    { "jabon de baño", "icon_suavizante_champu_gel_jabon.svg" },
    { "desodorante", "icon_suavizante_champu_gel_jabon.svg" },
    { "desodorantes", "icon_suavizante_champu_gel_jabon.svg" },
    { "colonia", "icon_suavizante_champu_gel_jabon.svg" },
    { "perfume", "icon_suavizante_champu_gel_jabon.svg" },
    { "crema corporal", "icon_suavizante_champu_gel_jabon.svg" },
    { "crema manos", "icon_suavizante_champu_gel_jabon.svg" },
    { "crema facial", "icon_suavizante_champu_gel_jabon.svg" },
    { "protector solar", "icon_suavizante_champu_gel_jabon.svg" },
    { "bronceador", "icon_suavizante_champu_gel_jabon.svg" },
    { "espuma afeitar", "icon_cuchilla_afeitar_depilar.svg" },
    { "maquinilla afeitar", "icon_cuchilla_afeitar_depilar.svg" },
    { "cuchillas afeitar", "icon_cuchilla_afeitar_depilar.svg" },
    { "compresas", "icon_papel.svg" },
    { "tampones", "icon_papel.svg" },
    { "salvaslips", "icon_papel.svg" },
    { "algodon", "icon_papel.svg" },
    { "bastoncillos", "icon_papel.svg" },
    { "discos desmaquillantes", "icon_papel.svg" },
    { "toallitas desmaquillantes", "icon_papel.svg" },
    { "quitaesmalte", "icon_suavizante_champu_gel_jabon.svg" },
    { "esmalte uñas", "icon_suavizante_champu_gel_jabon.svg" },

    // =====================================================
    // BEBÉS
    // =====================================================

    { "pañal", "icon_bibi.svg" },
    { "pañales", "icon_bibi.svg" },
    { "panal", "icon_bibi.svg" },
    { "panales", "icon_bibi.svg" },
    { "dodot", "icon_bibi.svg" },
    { "huggies", "icon_bibi.svg" },
    { "biberon", "icon_bibi.svg" },
    { "biberones", "icon_bibi.svg" },
    { "chupete", "icon_bibi.svg" },
    { "chupetes", "icon_bibi.svg" },
    { "potito", "icon_bibi.svg" },
    { "potitos", "icon_bibi.svg" },
    { "papilla", "icon_bibi.svg" },
    { "papillas", "icon_bibi.svg" },
    { "leche infantil", "icon_bibi.svg" },
    { "leche de formula", "icon_bibi.svg" },
    { "toallitas bebe", "icon_bibi.svg" },
    { "crema pañal", "icon_bibi.svg" },
    { "crema panal", "icon_bibi.svg" },

    // =====================================================
    // FARMACIA Y BOTIQUÍN
    // =====================================================

    { "aspirina", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },
    { "enantyum", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },
    { "gelocatil", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },
    { "nolotil", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },
    { "antigripal", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },
    { "jarabe", "icon_botella.svg" },
    { "jarabes", "icon_botella.svg" },
    { "termometro", "icon_pastilla_ibuprofeno_paracetamol_medicacion_medicamento.svg" },
    { "tiritas", "icon_papel.svg" },
    { "vendas", "icon_papel.svg" },
    { "esparadrapo", "icon_papel.svg" },
    { "alcohol sanitario", "icon_botella.svg" },
    { "agua oxigenada", "icon_botella.svg" },
    { "suero fisiologico", "icon_botella.svg" },
    { "gasas esteriles", "icon_papel.svg" },
    { "mascarillas", "icon_guantes.svg" },

    // =====================================================
    // COCINA Y MENAJE
    // =====================================================

    { "vasos", "icon_vaso.svg" },
    { "tazas", "icon_vaso.svg" },
    { "taza", "icon_vaso.svg" },
    { "botella", "icon_botella.svg" },
    { "botellas", "icon_botella.svg" },
    { "termo", "icon_botella.svg" },
    { "termos", "icon_botella.svg" },
    { "fuente", "icon_plato.svg" },
    { "fuentes", "icon_plato.svg" },
    { "cazuela", "icon_sarten.svg" },
    { "cazuelas", "icon_sarten.svg" },
    { "olla", "icon_sarten.svg" },
    { "ollas", "icon_sarten.svg" },
    { "paellera", "icon_sarten.svg" },
    { "tupper", "icon_plato.svg" },
    { "tuppers", "icon_plato.svg" },
    { "fiambrera", "icon_plato.svg" },
    { "fiambreras", "icon_plato.svg" },
    { "abrebotellas", "icon_cuchillo.svg" },
    { "sacacorchos", "icon_cuchillo.svg" },
    { "tenedor", "icon_cubierto.svg" },
    { "tenedores", "icon_cubierto.svg" },
    { "cuchara", "icon_cubierto.svg" },
    { "cucharas", "icon_cubierto.svg" },
    { "cucharillas", "icon_cubierto.svg" },
    { "espumadera", "icon_cubierto.svg" },
    { "espátula", "icon_cubierto.svg" },
    { "espatula", "icon_cubierto.svg" },
    { "tabla cortar", "icon_cuchillo.svg" },
    { "papel aluminio", "icon_papel.svg" },
    { "papel albal", "icon_papel.svg" },
    { "film transparente", "icon_papel.svg" },
    { "papel vegetal", "icon_papel.svg" },
    { "moldes", "icon_plato.svg" },

    // =====================================================
    // MARCAS Y PRODUCTOS VARIOS
    // =====================================================

    { "nespresso", "icon_bebida.svg" },
    { "dolce gusto", "icon_bebida.svg" },
    { "starbucks", "icon_bebida.svg" },
    { "pringles", "icon_patata_frita_conge.svg" },
    { "lays", "icon_patata_frita_conge.svg" },
    { "ruffles", "icon_patata_frita_conge.svg" },
    { "cheetos", "icon_patata_frita_conge.svg" },
    { "oreo", "icon_galleta.svg" },
    { "principe", "icon_galleta.svg" },
    { "fontaneda", "icon_galleta.svg" },
    { "tosta rica", "icon_galleta.svg" },
    { "nocilla", "icon_choco.svg" },
    { "nutella", "icon_choco.svg" },
    { "kinder", "icon_choco.svg" },
    { "milka", "icon_choco.svg" },
    { "valor", "icon_choco.svg" },
    { "haribo", "icon_chuche.svg" },
    { "chupa chups", "icon_chuche.svg" },
    { "m&m", "icon_choco.svg" },
    { "mm", "icon_choco.svg" },
    { "toblerone", "icon_choco.svg" },
};



    private static readonly List<(string[] Palabras, string Icono)> IconosNormalizados =
        Iconos
            .Concat(Alias)
            .Select(x => (
                Palabras: ObtenerPalabras(Normalizar(x.Key)),
                Icono: x.Value
            ))
            .OrderByDescending(x => string.Join(" ",x.Palabras).Length)
            .ToList();


    public static string ObtenerIcono(string nombreProducto)
    {
        if (string.IsNullOrWhiteSpace(nombreProducto))
            return "icon_product.svg";

        string nombreNormalizado = Normalizar(nombreProducto);
        string[] palabrasProducto = ObtenerPalabras(nombreNormalizado);

        foreach (var icono in IconosNormalizados)
        {
            if (CoincidePalabras(palabrasProducto,icono.Palabras))
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Producto: {nombreProducto} | Icono: {icono.Icono}");

                return icono.Icono;
            }
        }

        return "icon_product.svg";
    }

    private static string Normalizar(string texto)
    {
        string normalizado = texto
            .ToLowerInvariant()
            .Normalize(NormalizationForm.FormD);

        StringBuilder resultado = new();

        foreach (char caracter in normalizado)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caracter)
                != UnicodeCategory.NonSpacingMark)
            {
                resultado.Append(caracter);
            }
        }

        return resultado
            .ToString()
            .Normalize(NormalizationForm.FormC);
    }

    private static string[] ObtenerPalabras(string texto)
    {
        return Regex.Matches(texto,@"\p{L}+")
            .Select(x => x.Value)
            .ToArray();
    }

    private static bool CoincidePalabras(
        string[] palabrasProducto,
        string[] palabrasIcono)
    {
        if (palabrasIcono.Length == 0 ||
            palabrasIcono.Length > palabrasProducto.Length)
        {
            return false;
        }

        for (int i = 0; i <= palabrasProducto.Length - palabrasIcono.Length; i++)
        {
            bool coincide = true;

            for (int j = 0; j < palabrasIcono.Length; j++)
            {
                string palabraProducto = palabrasProducto[i + j];
                string palabraIcono = palabrasIcono[j];

                bool coincidePalabra =
                    palabraProducto == palabraIcono ||
                    palabraProducto == palabraIcono + "s" ||
                    palabraProducto == palabraIcono + "es";

                if (!coincidePalabra)
                {
                    coincide = false;
                    break;
                }
            }

            if (coincide)
                return true;
        }

        return false;
    }
}