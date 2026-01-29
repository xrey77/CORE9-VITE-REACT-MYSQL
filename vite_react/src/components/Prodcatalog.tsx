import axios from "axios"
import { useState, useEffect } from "react"
import { Link } from "react-router-dom"

const api = axios.create({
  baseURL: "http://localhost:5201",
  headers: {'Accept': 'application/json',
            'Content-Type': 'application/json'}
})

const toDecimal = (number: any) => {
  const formatter = new Intl.NumberFormat('en-US', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  });
  return formatter.format(number);
};
export default function Prodcatalog() {
    let [page, setPage] = useState<number>(1);
    let [prods, setProds] = useState<[]>([]);
    let [totpage, setTotpage] = useState<number>(0);
    const [message, setMessage] = useState('');

    const fetchCatalog = async (pg: any) => {
      api.get(`/api/products/list/${pg}`)
      .then((res: any) => {
        setProds(res.data.products);
        setPage(res.data.page);
        setTotpage(res.data.totpage);
      }, (error: any) => {
          if (error.respose) {
              setMessage(error.response.data.message);
          }else {
              setMessage(error.message);            
          }
          setTimeout(() => {
            setMessage('');
          }, 3000);
          return;
      });      
    }

    useEffect(() => {
      fetchCatalog(page)
    },[page]);

    const firstPage = (event: any) => {
        event.preventDefault();    
        page = 1;
        return fetchCatalog(page);
      }
    
      const nextPage = (event: any) => {
        event.preventDefault();    
        if (page == totpage) {
            page = 0;
            setPage(totpage);
            return;
        } else {
          page++;
          return fetchCatalog(page);  
        }
      }
    
      const prevPage = (event: any) => {
        event.preventDefault();    
        if (page === 1) {
          setPage(1);
          return;
          }
          page--;
          return fetchCatalog(page);
      }
    
      const lastPage = (event: any) => {
        event.preventDefault();
        page = totpage;
        return fetchCatalog(page);
      }

    return(
    <div className="container mt-2 mb-9">
            <h3 className="text-warning embossed mt-3">&nbsp;&nbsp;&nbsp;Products Catalog</h3>
            <div className="text-warning">{message}</div>
            <div className="card-group mb-3">
            {prods.map((item) => {
                    return (
                      <div className='col-md-4'>
                      <div key={item['id']} className="card mx-3 mt-3">
                          <img src={`http://localhost:5201/products/${item['productPicture']}`} className="card-img-top product-size" alt=""/>
                          <div className="card-body">
                            <h5 className="card-title">Descriptions</h5>
                            <p className="card-text desc-h">{item['descriptions']}</p>
                          </div>
                          <div className="card-footer">
                            <p className="card-text text-danger"><span className="text-dark">PRICE :</span>&nbsp;<strong>&#8369;{toDecimal(item['sellPrice'])}</strong></p>
                          </div>  
                      </div>
                      
                      </div>
        
                      );
            })}
          </div>    

        <div className='container'>
        <nav aria-label="Page navigation example">
        <ul className="pagination sm">
          <li className="page-item"><Link onClick={lastPage} className="page-link sm" to="/#">Last</Link></li>
          <li className="page-item"><Link onClick={prevPage} className="page-link sm" to="/#">Previous</Link></li>
          <li className="page-item"><Link onClick={nextPage} className="page-link sm" to="/#">Next</Link></li>
          <li className="page-item"><Link onClick={firstPage} className="page-link sm" to="/#">First</Link></li>
          <li className="page-item page-link text-danger sm">Page&nbsp;{page} of&nbsp;{totpage}</li>
        </ul>
      </nav>
      <br/><br/>
      </div>
  </div>
  )
}
