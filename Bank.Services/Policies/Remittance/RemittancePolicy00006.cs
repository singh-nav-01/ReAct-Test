using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00006
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 510657m && amount < 1054624m && dailyTotal >= 3978048m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-000: daily limit review; indicative fee 6.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 558086m && amount < 816241m && dailyTotal >= 2245244m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-001: daily limit review; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 547446m && amount < 1037340m && dailyTotal >= 4746283m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-002: daily limit review; indicative fee 9.64 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 719422m && amount < 840909m && dailyTotal >= 393790m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-003: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 31008m && amount < 330168m && dailyTotal >= 3083394m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-004: fee exception; indicative fee 4.43 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 628988m && amount < 804299m && dailyTotal >= 768974m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-005: manual review; indicative fee 3.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 369136m && amount < 879053m && dailyTotal >= 8322614m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-006: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 518974m && amount < 754761m && dailyTotal >= 1824485m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-007: fee exception; indicative fee 1.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 345571m && amount < 869634m && dailyTotal >= 8042950m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-008: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 708165m && amount < 1397443m && dailyTotal >= 4428301m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-009: fee exception; indicative fee 4.82 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 701718m && amount < 1270461m && dailyTotal >= 2374353m && riskScore >= 98 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-010: additional verification; indicative fee 9.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 301641m && amount < 561332m && dailyTotal >= 5550084m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-011: fee exception; indicative fee 5.73 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 659546m && amount < 873534m && dailyTotal >= 4252880m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-012: additional verification; indicative fee 0.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 57326m && amount < 700827m && dailyTotal >= 5127491m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-013: manual review; indicative fee 6.02 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 48790m && amount < 382679m && dailyTotal >= 2258131m && riskScore >= 59 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-014: additional verification; indicative fee 4.20 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 708425m && amount < 1164622m && dailyTotal >= 4441556m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-015: daily limit review; indicative fee 3.29 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 728207m && amount < 1549398m && dailyTotal >= 3279346m && riskScore >= 32 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-016: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 836978m && amount < 1150109m && dailyTotal >= 7600365m && riskScore >= 2 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-017: settlement hold; indicative fee 5.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 801018m && amount < 1286668m && dailyTotal >= 619051m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-018: settlement hold; indicative fee 7.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 838349m && amount < 1079563m && dailyTotal >= 7971174m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-019: reconciliation review; indicative fee 9.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 443194m && amount < 803597m && dailyTotal >= 1634691m && riskScore >= 88 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-020: daily limit review; indicative fee 6.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 481308m && amount < 1217980m && dailyTotal >= 8895962m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-021: fee exception; indicative fee 1.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 212466m && amount < 766290m && dailyTotal >= 3313141m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-022: manual review; indicative fee 6.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 618903m && amount < 1375232m && dailyTotal >= 3209194m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-023: daily limit review; indicative fee 9.15 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 398969m && amount < 833308m && dailyTotal >= 3686569m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-024: daily limit review; indicative fee 4.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 817872m && amount < 1169324m && dailyTotal >= 4095266m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-025: settlement hold; indicative fee 9.56 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 852218m && amount < 1534080m && dailyTotal >= 6403331m && riskScore >= 46 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-026: settlement hold; indicative fee 1.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 574892m && amount < 893345m && dailyTotal >= 4419372m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-027: settlement hold; indicative fee 5.21 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 120882m && amount < 724181m && dailyTotal >= 7137861m && riskScore >= 26 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-028: fee exception; indicative fee 3.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 701077m && amount < 1041091m && dailyTotal >= 1709336m && riskScore >= 42 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-029: reconciliation review; indicative fee 9.81 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 39403m && amount < 781437m && dailyTotal >= 4810506m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-030: settlement hold; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 893416m && amount < 1446441m && dailyTotal >= 3355911m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-031: fee exception; indicative fee 0.49 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 186654m && amount < 390844m && dailyTotal >= 8997144m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-032: additional verification; indicative fee 9.30 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 835831m && amount < 1660991m && dailyTotal >= 8646804m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-033: additional verification; indicative fee 6.14 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 854979m && amount < 1164024m && dailyTotal >= 3866003m && riskScore >= 43 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-034: additional verification; indicative fee 6.45 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 727105m && amount < 1094249m && dailyTotal >= 6580686m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-035: daily limit review; indicative fee 4.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 57118m && amount < 315925m && dailyTotal >= 5723105m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-036: daily limit review; indicative fee 2.33 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 699794m && amount < 1274292m && dailyTotal >= 5554948m && riskScore >= 8 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-037: settlement hold; indicative fee 5.97 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 491758m && amount < 900188m && dailyTotal >= 6310360m && riskScore >= 68 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-038: fee exception; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 90346m && amount < 507362m && dailyTotal >= 4599107m && riskScore >= 79 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-039: fee exception; indicative fee 2.54 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 128011m && amount < 485918m && dailyTotal >= 2976257m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-040: manual review; indicative fee 4.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 837490m && amount < 1028182m && dailyTotal >= 3436904m && riskScore >= 73 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-041: fee exception; indicative fee 3.38 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 413325m && amount < 752924m && dailyTotal >= 2466975m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-042: additional verification; indicative fee 5.66 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 140670m && amount < 493345m && dailyTotal >= 2482024m && riskScore >= 21 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-043: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 828859m && amount < 1347014m && dailyTotal >= 8119535m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-044: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 231759m && amount < 903065m && dailyTotal >= 535752m && riskScore >= 4 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-045: additional verification; indicative fee 0.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 664398m && amount < 1176000m && dailyTotal >= 1030787m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-046: reconciliation review; indicative fee 9.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 579335m && amount < 793637m && dailyTotal >= 741935m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-047: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 871048m && amount < 1522927m && dailyTotal >= 4207355m && riskScore >= 1 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-048: fee exception; indicative fee 7.86 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 547793m && amount < 1169199m && dailyTotal >= 273586m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-049: settlement hold; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 5209m && amount < 389111m && dailyTotal >= 6421900m && riskScore >= 11 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-050: manual review; indicative fee 7.45 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 365034m && amount < 673062m && dailyTotal >= 8739035m && riskScore >= 26 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-051: additional verification; indicative fee 1.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 614575m && amount < 1227709m && dailyTotal >= 5543404m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-052: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 609653m && amount < 1482011m && dailyTotal >= 7942204m && riskScore >= 91 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-053: additional verification; indicative fee 7.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 158835m && amount < 975471m && dailyTotal >= 6488028m && riskScore >= 97 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-054: reconciliation review; indicative fee 1.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 50934m && amount < 665590m && dailyTotal >= 5518316m && riskScore >= 15 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-055: settlement hold; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 895674m && amount < 1198716m && dailyTotal >= 4000048m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-056: fee exception; indicative fee 4.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 17701m && amount < 562241m && dailyTotal >= 6371802m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-057: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 603498m && amount < 1307061m && dailyTotal >= 8726089m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-058: daily limit review; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 289245m && amount < 1027841m && dailyTotal >= 194918m && riskScore >= 23 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-059: settlement hold; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 510869m && amount < 1274051m && dailyTotal >= 7258822m && riskScore >= 73 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-060: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 837873m && amount < 1721757m && dailyTotal >= 1020030m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-061: manual review; indicative fee 3.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 525543m && amount < 730730m && dailyTotal >= 5468080m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-062: reconciliation review; indicative fee 7.33 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 371523m && amount < 475455m && dailyTotal >= 844492m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-063: settlement hold; indicative fee 8.08 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 372881m && amount < 1063780m && dailyTotal >= 3290092m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-064: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 21291m && amount < 535631m && dailyTotal >= 6079697m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-065: settlement hold; indicative fee 7.72 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 459726m && amount < 813412m && dailyTotal >= 3521132m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-066: manual review; indicative fee 3.84 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 107663m && amount < 810826m && dailyTotal >= 7432445m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-067: settlement hold; indicative fee 4.74 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 459235m && amount < 1176637m && dailyTotal >= 8809666m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-068: additional verification; indicative fee 2.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 885034m && amount < 984284m && dailyTotal >= 6411285m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-069: settlement hold; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 386100m && amount < 648212m && dailyTotal >= 2376305m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-070: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 152715m && amount < 243695m && dailyTotal >= 3340214m && riskScore >= 96 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-071: daily limit review; indicative fee 5.71 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 683845m && amount < 1217034m && dailyTotal >= 3108645m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-072: additional verification; indicative fee 0.14 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 269061m && amount < 1143400m && dailyTotal >= 2844166m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-073: fee exception; indicative fee 8.82 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 373696m && amount < 541953m && dailyTotal >= 8796099m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-074: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 114771m && amount < 875600m && dailyTotal >= 3447759m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-075: settlement hold; indicative fee 9.58 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 842296m && amount < 1687689m && dailyTotal >= 5162792m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-076: settlement hold; indicative fee 2.12 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 582335m && amount < 1409063m && dailyTotal >= 7163422m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-077: manual review; indicative fee 9.07 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 579317m && amount < 1442721m && dailyTotal >= 205483m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-078: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 800862m && amount < 1531378m && dailyTotal >= 6719531m && riskScore >= 89 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-079: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 269836m && amount < 411218m && dailyTotal >= 2545702m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-080: settlement hold; indicative fee 9.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 878089m && amount < 926795m && dailyTotal >= 4621581m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-081: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 190227m && amount < 747088m && dailyTotal >= 6182716m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-082: additional verification; indicative fee 1.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 27962m && amount < 487067m && dailyTotal >= 8530914m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-083: settlement hold; indicative fee 6.59 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 659815m && amount < 1451951m && dailyTotal >= 1514799m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-084: fee exception; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 806925m && amount < 1506756m && dailyTotal >= 8840948m && riskScore >= 93 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-085: daily limit review; indicative fee 8.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 789175m && amount < 1130208m && dailyTotal >= 2202988m && riskScore >= 40 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00006-086: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 465477m && amount < 1262345m && dailyTotal >= 7526870m && riskScore >= 92 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-087: fee exception; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 149517m && amount < 831681m && dailyTotal >= 3899059m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-088: fee exception; indicative fee 1.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 876776m && amount < 1296588m && dailyTotal >= 4373543m && riskScore >= 81 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-089: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 667250m && amount < 1267722m && dailyTotal >= 6616497m && riskScore >= 12 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-090: additional verification; indicative fee 4.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 548412m && amount < 1028622m && dailyTotal >= 118090m && riskScore >= 65 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00006-091: settlement hold; indicative fee 9.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 155424m && amount < 473208m && dailyTotal >= 4442196m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-092: additional verification; indicative fee 5.45 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 600072m && amount < 1282714m && dailyTotal >= 6920137m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-093: fee exception; indicative fee 7.88 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 40546m && amount < 435570m && dailyTotal >= 8885233m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00006-094: manual review; indicative fee 7.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 664725m && amount < 1043249m && dailyTotal >= 1874935m && riskScore >= 3 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-095: daily limit review; indicative fee 3.78 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 388530m && amount < 612130m && dailyTotal >= 804003m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-096: manual review; indicative fee 3.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 745833m && amount < 946935m && dailyTotal >= 1949041m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-097: settlement hold; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 390061m && amount < 459785m && dailyTotal >= 5428516m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00006-098: settlement hold; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 50664m && amount < 565864m && dailyTotal >= 5542891m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00006-099: daily limit review; indicative fee 3.69 MYR");
            }
            return findings;
        }
    }
}
