using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StajTakipUygulama.Data;

public sealed class Db
{
    private readonly string _connectionString;

    public Db()
    {
        _connectionString = ConfigurationManager.ConnectionStrings["StajTakipDb"]?.ConnectionString
            ?? throw new InvalidOperationException("App.config içinde StajTakipDb bağlantı dizesi bulunamadı.");
    }

    private SqlConnection CreateConnection() => new(_connectionString);

    public DataTable StajListele(string? durum)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand("dbo.sp_StajListele", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@Durum", SqlDbType.NVarChar, 20).Value =
            string.IsNullOrWhiteSpace(durum) || durum == "Tümü" ? DBNull.Value : durum;

        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        conn.Open();
        da.Fill(dt);
        return dt;
    }

    public void StajDurumGuncelle(int stajId, string yeniDurum)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand("dbo.sp_StajDurumGuncelle", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@StajID", SqlDbType.Int).Value = stajId;
        cmd.Parameters.Add("@YeniDurum", SqlDbType.NVarChar, 20).Value = yeniDurum;

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public int StajBasvurusuOlustur(int ogrenciId, int firmaId, int danismanId, DateTime baslangic, DateTime bitis)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand("dbo.sp_StajBasvurusuOlustur", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;
        cmd.Parameters.Add("@FirmaID", SqlDbType.Int).Value = firmaId;
        cmd.Parameters.Add("@DanismanID", SqlDbType.Int).Value = danismanId;
        cmd.Parameters.Add("@BaslangicTarihi", SqlDbType.Date).Value = baslangic.Date;
        cmd.Parameters.Add("@BitisTarihi", SqlDbType.Date).Value = bitis.Date;

        var outParam = new SqlParameter("@YeniStajID", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };
        cmd.Parameters.Add(outParam);

        conn.Open();
        cmd.ExecuteNonQuery();
        return outParam.Value == DBNull.Value ? 0 : Convert.ToInt32(outParam.Value);
    }

    public DataTable OgrenciStajGecmisi(int ogrenciId)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand("SELECT StajID, FirmaAdi, BaslangicTarihi, BitisTarihi, Durum FROM dbo.fn_OgrenciStajGecmisi(@OgrenciID)", conn);
        cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;

        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        conn.Open();
        da.Fill(dt);
        return dt;
    }

    public DataTable AktifStajlariGetir() => SorguGetir("SELECT * FROM dbo.vw_AktifStajlar ORDER BY StajID DESC");

    public DataTable BolumRaporuGetir() => SorguGetir(@"
        SELECT b.BolumAdi,
               COUNT(s.StajID) AS ToplamStaj,
               SUM(CASE WHEN s.Durum = N'Onaylandı' THEN 1 ELSE 0 END) AS OnayliStaj
        FROM dbo.Bolumler b
        LEFT JOIN dbo.Ogrenciler o ON b.BolumID = o.BolumID
        LEFT JOIN dbo.Stajlar s ON o.OgrenciID = s.OgrenciID
        GROUP BY b.BolumAdi");

    public DataTable SonLoglariGetir() => SorguGetir("SELECT TOP 50 * FROM dbo.StajLog ORDER BY LogID DESC");

    public DataTable OgrencileriGetir() => SorguGetir(@"
        SELECT o.OgrenciID,
               o.OgrenciNo + N' - ' + o.Ad + N' ' + o.Soyad + N' (' + b.BolumAdi + N')' AS Gorunen
        FROM dbo.Ogrenciler o
        INNER JOIN dbo.Bolumler b ON o.BolumID = b.BolumID
        ORDER BY o.Ad, o.Soyad");

    public DataTable AktifFirmalariGetir() => SorguGetir(@"
        SELECT FirmaID,
               FirmaAdi + N' (' + Sehir + N' - Kontenjan: ' + CAST(Kontenjan AS NVARCHAR(10)) + N')' AS Gorunen
        FROM dbo.Firmalar
        WHERE AktifMi = 1
        ORDER BY FirmaAdi");

    public DataTable DanismanlariGetir() => SorguGetir(@"
        SELECT d.DanismanID,
               d.Ad + N' ' + d.Soyad + N' (' + b.BolumAdi + N')' AS Gorunen
        FROM dbo.Danismanlar d
        INNER JOIN dbo.Bolumler b ON d.BolumID = b.BolumID
        ORDER BY d.Ad, d.Soyad");

    private DataTable SorguGetir(string sql)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        using var da = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        conn.Open();
        da.Fill(dt);
        return dt;
    }
}