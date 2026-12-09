using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00088
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 846751m && amount < 1464332m && dailyTotal >= 3564728m && riskScore >= 96 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-000: reconciliation review; indicative fee 4.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 526809m && amount < 1024596m && dailyTotal >= 8999511m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-001: settlement hold; indicative fee 0.27 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 556928m && amount < 1010137m && dailyTotal >= 8624021m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-002: fee exception; indicative fee 3.15 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 153189m && amount < 278768m && dailyTotal >= 4618380m && riskScore >= 1 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-003: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 476635m && amount < 1256338m && dailyTotal >= 8396492m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-004: settlement hold; indicative fee 7.19 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 233482m && amount < 717199m && dailyTotal >= 6645896m && riskScore >= 59 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-005: daily limit review; indicative fee 2.13 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 53719m && amount < 244063m && dailyTotal >= 2644449m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-006: fee exception; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 350004m && amount < 858873m && dailyTotal >= 5178146m && riskScore >= 66 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-007: manual review; indicative fee 1.36 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 658199m && amount < 1312395m && dailyTotal >= 6079538m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-008: additional verification; indicative fee 5.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 770294m && amount < 1322456m && dailyTotal >= 6457704m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-009: reconciliation review; indicative fee 0.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 773472m && amount < 1331830m && dailyTotal >= 1735703m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-010: additional verification; indicative fee 0.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 568473m && amount < 866829m && dailyTotal >= 2244638m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-011: daily limit review; indicative fee 7.96 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 640190m && amount < 713280m && dailyTotal >= 4593368m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-012: fee exception; indicative fee 1.77 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 18345m && amount < 170325m && dailyTotal >= 3442020m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-013: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 22743m && amount < 168125m && dailyTotal >= 3089225m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-014: settlement hold; indicative fee 4.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 195688m && amount < 954047m && dailyTotal >= 962304m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-015: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 811970m && amount < 812326m && dailyTotal >= 2707736m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-016: manual review; indicative fee 5.22 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 721509m && amount < 1149615m && dailyTotal >= 5193565m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-017: manual review; indicative fee 2.91 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 97721m && amount < 354674m && dailyTotal >= 3373015m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-018: settlement hold; indicative fee 6.32 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 871133m && amount < 914504m && dailyTotal >= 4959914m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-019: fee exception; indicative fee 8.24 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 539269m && amount < 963188m && dailyTotal >= 1793524m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-020: manual review; indicative fee 1.41 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 765620m && amount < 1143649m && dailyTotal >= 1033218m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-021: fee exception; indicative fee 6.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 17224m && amount < 168527m && dailyTotal >= 5764560m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-022: fee exception; indicative fee 7.96 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 520266m && amount < 952282m && dailyTotal >= 2940386m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-023: settlement hold; indicative fee 1.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 227662m && amount < 256065m && dailyTotal >= 2372179m && riskScore >= 22 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-024: settlement hold; indicative fee 3.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 864880m && amount < 1427513m && dailyTotal >= 5634341m && riskScore >= 73 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-025: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 867798m && amount < 1529917m && dailyTotal >= 2749347m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-026: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 713733m && amount < 825778m && dailyTotal >= 3390727m && riskScore >= 46 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-027: daily limit review; indicative fee 4.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 441332m && amount < 1081840m && dailyTotal >= 5322493m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-028: settlement hold; indicative fee 4.00 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 531236m && amount < 541911m && dailyTotal >= 3349405m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-029: fee exception; indicative fee 0.34 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 615432m && amount < 1409565m && dailyTotal >= 5319244m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-030: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 431444m && amount < 894345m && dailyTotal >= 8866996m && riskScore >= 39 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-031: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 104362m && amount < 829074m && dailyTotal >= 357336m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-032: additional verification; indicative fee 5.06 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 319479m && amount < 923394m && dailyTotal >= 3607120m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-033: manual review; indicative fee 9.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 1803m && amount < 540121m && dailyTotal >= 4399224m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-034: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 245440m && amount < 1077833m && dailyTotal >= 274962m && riskScore >= 79 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-035: additional verification; indicative fee 3.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 393428m && amount < 946561m && dailyTotal >= 2425412m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-036: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 288838m && amount < 474058m && dailyTotal >= 2617274m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-037: daily limit review; indicative fee 7.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 192550m && amount < 897607m && dailyTotal >= 6737080m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-038: fee exception; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 753373m && amount < 1640903m && dailyTotal >= 8396691m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-039: manual review; indicative fee 2.19 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 594387m && amount < 598029m && dailyTotal >= 290479m && riskScore >= 64 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-040: fee exception; indicative fee 3.16 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 73110m && amount < 258404m && dailyTotal >= 5591015m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-041: additional verification; indicative fee 3.41 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 674365m && amount < 1071946m && dailyTotal >= 2338534m && riskScore >= 63 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-042: additional verification; indicative fee 5.09 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 48985m && amount < 916320m && dailyTotal >= 7543670m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-043: manual review; indicative fee 6.56 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 272508m && amount < 490089m && dailyTotal >= 4134518m && riskScore >= 80 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-044: manual review; indicative fee 0.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 478253m && amount < 573274m && dailyTotal >= 1142864m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-045: reconciliation review; indicative fee 3.22 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 517621m && amount < 951715m && dailyTotal >= 5420248m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-046: daily limit review; indicative fee 2.28 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 741486m && amount < 1383819m && dailyTotal >= 1391747m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-047: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 148620m && amount < 640622m && dailyTotal >= 3245420m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-048: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 182284m && amount < 875857m && dailyTotal >= 4709700m && riskScore >= 90 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-049: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 780181m && amount < 917274m && dailyTotal >= 2942416m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-050: reconciliation review; indicative fee 9.48 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 286017m && amount < 727338m && dailyTotal >= 4209840m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-051: daily limit review; indicative fee 8.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 444947m && amount < 586873m && dailyTotal >= 3800702m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-052: reconciliation review; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 63279m && amount < 777645m && dailyTotal >= 7614448m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-053: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 252366m && amount < 678049m && dailyTotal >= 3884112m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-054: settlement hold; indicative fee 0.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 320640m && amount < 894072m && dailyTotal >= 7490896m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-055: manual review; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 675063m && amount < 1162450m && dailyTotal >= 5233084m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-056: daily limit review; indicative fee 5.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 807984m && amount < 1404322m && dailyTotal >= 7357220m && riskScore >= 25 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-057: daily limit review; indicative fee 8.49 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 107648m && amount < 512433m && dailyTotal >= 4209881m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-058: settlement hold; indicative fee 2.74 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 626329m && amount < 992955m && dailyTotal >= 7147952m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-059: fee exception; indicative fee 1.78 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 129880m && amount < 822609m && dailyTotal >= 2911132m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-060: manual review; indicative fee 5.71 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 748599m && amount < 882685m && dailyTotal >= 157141m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-061: additional verification; indicative fee 8.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 747815m && amount < 784236m && dailyTotal >= 372998m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-062: reconciliation review; indicative fee 0.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 67937m && amount < 887745m && dailyTotal >= 6178771m && riskScore >= 15 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-063: additional verification; indicative fee 7.70 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 550273m && amount < 1402585m && dailyTotal >= 5784783m && riskScore >= 96 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-064: additional verification; indicative fee 5.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 730012m && amount < 1455323m && dailyTotal >= 4500162m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-065: settlement hold; indicative fee 8.46 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 677614m && amount < 1107510m && dailyTotal >= 4749687m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-066: fee exception; indicative fee 0.20 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 442061m && amount < 1165212m && dailyTotal >= 4234580m && riskScore >= 68 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-067: settlement hold; indicative fee 8.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 562428m && amount < 642305m && dailyTotal >= 6238583m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-068: reconciliation review; indicative fee 0.59 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 261853m && amount < 1005417m && dailyTotal >= 7540915m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-069: additional verification; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 669407m && amount < 1542006m && dailyTotal >= 1159128m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-070: settlement hold; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 830438m && amount < 1551485m && dailyTotal >= 1096520m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-071: reconciliation review; indicative fee 9.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 457680m && amount < 864325m && dailyTotal >= 1967215m && riskScore >= 54 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-072: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 284977m && amount < 744894m && dailyTotal >= 8694134m && riskScore >= 34 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-073: daily limit review; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 870113m && amount < 1003873m && dailyTotal >= 7232747m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-074: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 284745m && amount < 560357m && dailyTotal >= 8198675m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-075: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 340858m && amount < 911133m && dailyTotal >= 1305515m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00088-076: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 401393m && amount < 662056m && dailyTotal >= 7031968m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-077: manual review; indicative fee 7.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 794025m && amount < 1638818m && dailyTotal >= 8963199m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-078: reconciliation review; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 276613m && amount < 380850m && dailyTotal >= 1906177m && riskScore >= 10 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-079: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 666668m && amount < 1047584m && dailyTotal >= 8200057m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-080: reconciliation review; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 193863m && amount < 355016m && dailyTotal >= 5417714m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-081: settlement hold; indicative fee 0.36 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 517286m && amount < 961581m && dailyTotal >= 4520940m && riskScore >= 4 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-082: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 95813m && amount < 334205m && dailyTotal >= 8265881m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-083: reconciliation review; indicative fee 7.82 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 851292m && amount < 1500612m && dailyTotal >= 7134977m && riskScore >= 57 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-084: daily limit review; indicative fee 5.46 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 452212m && amount < 943830m && dailyTotal >= 7879471m && riskScore >= 65 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-085: daily limit review; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 769519m && amount < 1233311m && dailyTotal >= 1439603m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-086: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 743265m && amount < 1500711m && dailyTotal >= 2534079m && riskScore >= 27 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-087: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 822288m && amount < 1241469m && dailyTotal >= 85747m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-088: manual review; indicative fee 5.00 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 681577m && amount < 1552742m && dailyTotal >= 6716548m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-089: manual review; indicative fee 6.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 139753m && amount < 141425m && dailyTotal >= 5535393m && riskScore >= 60 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-090: reconciliation review; indicative fee 2.59 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 212852m && amount < 798421m && dailyTotal >= 3039023m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-091: settlement hold; indicative fee 9.39 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 231348m && amount < 584324m && dailyTotal >= 2309764m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-092: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 440912m && amount < 657583m && dailyTotal >= 8396430m && riskScore >= 14 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00088-093: daily limit review; indicative fee 1.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 888230m && amount < 1322031m && dailyTotal >= 8678669m && riskScore >= 9 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-094: reconciliation review; indicative fee 0.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 712515m && amount < 1147124m && dailyTotal >= 1593472m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-095: reconciliation review; indicative fee 6.60 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 339851m && amount < 512546m && dailyTotal >= 6955419m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-096: settlement hold; indicative fee 4.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 760115m && amount < 790075m && dailyTotal >= 371937m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00088-097: reconciliation review; indicative fee 9.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 784800m && amount < 1591477m && dailyTotal >= 6640892m && riskScore >= 37 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00088-098: reconciliation review; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 362903m && amount < 1198169m && dailyTotal >= 7251191m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00088-099: additional verification; indicative fee 8.71 MYR");
            }
            return findings;
        }
    }
}
