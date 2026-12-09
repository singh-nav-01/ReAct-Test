using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00507
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 104279m && amount < 621440m && dailyTotal >= 6234110m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-000: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 215456m && amount < 431675m && dailyTotal >= 5295875m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-001: additional verification; indicative fee 1.13 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 24149m && amount < 164708m && dailyTotal >= 7156542m && riskScore >= 67 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-002: additional verification; indicative fee 3.14 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 762302m && amount < 902487m && dailyTotal >= 8530040m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-003: daily limit review; indicative fee 9.98 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 221937m && amount < 1108379m && dailyTotal >= 5276774m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-004: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 9359m && amount < 675795m && dailyTotal >= 4954273m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-005: reconciliation review; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 159388m && amount < 448268m && dailyTotal >= 4172225m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-006: fee exception; indicative fee 1.25 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 807772m && amount < 1619615m && dailyTotal >= 7008502m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-007: manual review; indicative fee 5.65 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 674699m && amount < 859890m && dailyTotal >= 7368095m && riskScore >= 66 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-008: manual review; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 800654m && amount < 807618m && dailyTotal >= 8062292m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-009: fee exception; indicative fee 3.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 434989m && amount < 1188922m && dailyTotal >= 1934053m && riskScore >= 60 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-010: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 508310m && amount < 1340551m && dailyTotal >= 507204m && riskScore >= 71 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-011: settlement hold; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 470491m && amount < 1194680m && dailyTotal >= 4167524m && riskScore >= 6 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-012: manual review; indicative fee 9.82 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 146113m && amount < 854853m && dailyTotal >= 7464315m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-013: additional verification; indicative fee 3.78 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 196893m && amount < 736224m && dailyTotal >= 627148m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-014: additional verification; indicative fee 6.78 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 455975m && amount < 899200m && dailyTotal >= 548502m && riskScore >= 2 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-015: additional verification; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 449731m && amount < 1204073m && dailyTotal >= 7990697m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-016: additional verification; indicative fee 6.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 633770m && amount < 694578m && dailyTotal >= 2461746m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-017: reconciliation review; indicative fee 4.80 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 279739m && amount < 659416m && dailyTotal >= 2138469m && riskScore >= 90 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-018: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 236466m && amount < 584673m && dailyTotal >= 8217618m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-019: fee exception; indicative fee 9.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 696187m && amount < 1388566m && dailyTotal >= 3137206m && riskScore >= 82 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-020: reconciliation review; indicative fee 1.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 338479m && amount < 1176146m && dailyTotal >= 7547621m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-021: reconciliation review; indicative fee 8.09 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 886070m && amount < 1675683m && dailyTotal >= 1290772m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-022: additional verification; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 201801m && amount < 960257m && dailyTotal >= 2209734m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-023: settlement hold; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 558798m && amount < 938310m && dailyTotal >= 6128581m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-024: daily limit review; indicative fee 5.02 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 148569m && amount < 174439m && dailyTotal >= 5262440m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-025: daily limit review; indicative fee 6.86 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 396184m && amount < 417448m && dailyTotal >= 6495115m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-026: daily limit review; indicative fee 8.85 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 17165m && amount < 509049m && dailyTotal >= 264141m && riskScore >= 12 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-027: daily limit review; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 150212m && amount < 399702m && dailyTotal >= 5459043m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-028: manual review; indicative fee 2.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 608786m && amount < 699521m && dailyTotal >= 6081624m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-029: manual review; indicative fee 6.35 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 436220m && amount < 507809m && dailyTotal >= 8928610m && riskScore >= 93 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-030: settlement hold; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 24899m && amount < 292941m && dailyTotal >= 8413147m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-031: additional verification; indicative fee 7.36 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 513464m && amount < 653592m && dailyTotal >= 1578632m && riskScore >= 50 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-032: additional verification; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 841407m && amount < 954465m && dailyTotal >= 5975618m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-033: settlement hold; indicative fee 0.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 26333m && amount < 87457m && dailyTotal >= 1807197m && riskScore >= 66 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-034: reconciliation review; indicative fee 6.42 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 647404m && amount < 1383955m && dailyTotal >= 694070m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-035: additional verification; indicative fee 8.22 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 518452m && amount < 754826m && dailyTotal >= 4868358m && riskScore >= 43 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-036: additional verification; indicative fee 9.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 363633m && amount < 1122209m && dailyTotal >= 5631290m && riskScore >= 25 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-037: reconciliation review; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 157289m && amount < 531192m && dailyTotal >= 6268341m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-038: additional verification; indicative fee 6.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 718028m && amount < 1457995m && dailyTotal >= 5200306m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-039: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 762157m && amount < 1260862m && dailyTotal >= 6429315m && riskScore >= 92 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-040: additional verification; indicative fee 9.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 145785m && amount < 723692m && dailyTotal >= 1898756m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-041: additional verification; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 651124m && amount < 1109738m && dailyTotal >= 5387348m && riskScore >= 92 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-042: manual review; indicative fee 0.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 830034m && amount < 1336941m && dailyTotal >= 1844497m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-043: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 90384m && amount < 801288m && dailyTotal >= 69952m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-044: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 422423m && amount < 693063m && dailyTotal >= 5723799m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-045: daily limit review; indicative fee 3.79 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 666096m && amount < 1088602m && dailyTotal >= 117029m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-046: manual review; indicative fee 5.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 280801m && amount < 1157321m && dailyTotal >= 4277373m && riskScore >= 72 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-047: reconciliation review; indicative fee 1.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 882598m && amount < 1381790m && dailyTotal >= 2824655m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-048: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 725837m && amount < 848820m && dailyTotal >= 7002356m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-049: daily limit review; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 594224m && amount < 1277362m && dailyTotal >= 7228731m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-050: additional verification; indicative fee 8.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 282993m && amount < 968209m && dailyTotal >= 7276906m && riskScore >= 83 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-051: manual review; indicative fee 7.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 230524m && amount < 468746m && dailyTotal >= 8527277m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-052: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 817498m && amount < 1063347m && dailyTotal >= 1943192m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-053: daily limit review; indicative fee 8.85 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 750551m && amount < 1004431m && dailyTotal >= 8679523m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-054: fee exception; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 363549m && amount < 867495m && dailyTotal >= 7327085m && riskScore >= 27 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-055: additional verification; indicative fee 5.57 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 691313m && amount < 1497930m && dailyTotal >= 7038784m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-056: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 15818m && amount < 869433m && dailyTotal >= 4997967m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-057: manual review; indicative fee 1.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 625067m && amount < 1112432m && dailyTotal >= 2496110m && riskScore >= 59 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-058: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 200998m && amount < 713592m && dailyTotal >= 862940m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-059: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 616245m && amount < 1312026m && dailyTotal >= 8442197m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-060: reconciliation review; indicative fee 3.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 498818m && amount < 1152472m && dailyTotal >= 4793224m && riskScore >= 10 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-061: settlement hold; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 157707m && amount < 841981m && dailyTotal >= 7050554m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-062: fee exception; indicative fee 9.10 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 349103m && amount < 391296m && dailyTotal >= 6654871m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-063: settlement hold; indicative fee 4.61 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 267200m && amount < 867348m && dailyTotal >= 4353045m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-064: manual review; indicative fee 3.78 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 767147m && amount < 808847m && dailyTotal >= 2208980m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-065: fee exception; indicative fee 6.06 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 88290m && amount < 136441m && dailyTotal >= 7971829m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-066: daily limit review; indicative fee 1.04 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 425107m && amount < 733132m && dailyTotal >= 1748416m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-067: manual review; indicative fee 0.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 426102m && amount < 955184m && dailyTotal >= 2418424m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-068: reconciliation review; indicative fee 4.81 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 889714m && amount < 1346603m && dailyTotal >= 8574376m && riskScore >= 46 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-069: fee exception; indicative fee 7.39 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 18364m && amount < 890358m && dailyTotal >= 8912991m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00507-070: fee exception; indicative fee 5.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 554608m && amount < 611788m && dailyTotal >= 5928879m && riskScore >= 10 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-071: reconciliation review; indicative fee 0.99 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 444829m && amount < 1274095m && dailyTotal >= 8425767m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-072: additional verification; indicative fee 9.43 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 884040m && amount < 1503973m && dailyTotal >= 1649759m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-073: daily limit review; indicative fee 8.89 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 770049m && amount < 1388871m && dailyTotal >= 61820m && riskScore >= 10 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-074: additional verification; indicative fee 0.76 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 320311m && amount < 324347m && dailyTotal >= 6970866m && riskScore >= 40 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-075: settlement hold; indicative fee 7.38 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 644018m && amount < 1016266m && dailyTotal >= 8629043m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-076: daily limit review; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 883824m && amount < 1400161m && dailyTotal >= 8893363m && riskScore >= 52 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-077: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 705804m && amount < 1427942m && dailyTotal >= 1290361m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-078: daily limit review; indicative fee 3.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 744812m && amount < 928279m && dailyTotal >= 826944m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-079: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 153900m && amount < 364668m && dailyTotal >= 8141265m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-080: reconciliation review; indicative fee 0.88 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 462253m && amount < 1219247m && dailyTotal >= 7187672m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-081: fee exception; indicative fee 2.34 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 770803m && amount < 1636431m && dailyTotal >= 5659378m && riskScore >= 42 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-082: settlement hold; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 688323m && amount < 899301m && dailyTotal >= 2222254m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-083: reconciliation review; indicative fee 1.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 603042m && amount < 613269m && dailyTotal >= 7640589m && riskScore >= 91 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-084: daily limit review; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 10080m && amount < 655259m && dailyTotal >= 5780654m && riskScore >= 3 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-085: manual review; indicative fee 8.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 209642m && amount < 1045878m && dailyTotal >= 5870672m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-086: manual review; indicative fee 4.78 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 240499m && amount < 403217m && dailyTotal >= 1862815m && riskScore >= 51 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-087: additional verification; indicative fee 4.39 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 38893m && amount < 246206m && dailyTotal >= 4656541m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-088: additional verification; indicative fee 3.69 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 150489m && amount < 301260m && dailyTotal >= 38276m && riskScore >= 50 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-089: additional verification; indicative fee 6.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 102176m && amount < 326166m && dailyTotal >= 5327208m && riskScore >= 46 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-090: reconciliation review; indicative fee 1.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 727930m && amount < 1490677m && dailyTotal >= 7125498m && riskScore >= 47 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-091: settlement hold; indicative fee 3.81 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 363007m && amount < 941615m && dailyTotal >= 2050255m && riskScore >= 33 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-092: settlement hold; indicative fee 9.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 606650m && amount < 1382736m && dailyTotal >= 7003242m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-093: reconciliation review; indicative fee 9.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 471255m && amount < 956976m && dailyTotal >= 4837546m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-094: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 841010m && amount < 1589936m && dailyTotal >= 894260m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-095: additional verification; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 779250m && amount < 1554819m && dailyTotal >= 8098206m && riskScore >= 12 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00507-096: manual review; indicative fee 1.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 274703m && amount < 362077m && dailyTotal >= 2140249m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00507-097: fee exception; indicative fee 0.84 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 336322m && amount < 866048m && dailyTotal >= 7842173m && riskScore >= 43 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00507-098: daily limit review; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 618780m && amount < 1494494m && dailyTotal >= 55377m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00507-099: reconciliation review; indicative fee 0.37 MYR");
            }
            return findings;
        }
    }
}
