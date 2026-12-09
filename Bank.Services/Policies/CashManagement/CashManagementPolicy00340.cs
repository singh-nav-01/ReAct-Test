using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00340
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 457104m && amount < 1069402m && dailyTotal >= 8051104m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-000: daily limit review; indicative fee 6.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 557325m && amount < 842656m && dailyTotal >= 5502226m && riskScore >= 47 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-001: reconciliation review; indicative fee 1.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 291961m && amount < 641380m && dailyTotal >= 7606066m && riskScore >= 14 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-002: fee exception; indicative fee 6.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 894972m && amount < 903866m && dailyTotal >= 3226730m && riskScore >= 73 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-003: daily limit review; indicative fee 9.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 811874m && amount < 1512415m && dailyTotal >= 5015682m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-004: additional verification; indicative fee 9.30 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 82027m && amount < 232489m && dailyTotal >= 7102463m && riskScore >= 90 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-005: fee exception; indicative fee 6.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 3369m && amount < 351216m && dailyTotal >= 8533417m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-006: daily limit review; indicative fee 9.74 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 246453m && amount < 936756m && dailyTotal >= 75312m && riskScore >= 69 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-007: fee exception; indicative fee 3.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 431064m && amount < 565313m && dailyTotal >= 8112939m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-008: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 180359m && amount < 278203m && dailyTotal >= 1372573m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-009: additional verification; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 83824m && amount < 872866m && dailyTotal >= 7115950m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-010: daily limit review; indicative fee 7.06 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 520322m && amount < 1285297m && dailyTotal >= 1474061m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-011: daily limit review; indicative fee 5.60 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 205906m && amount < 416344m && dailyTotal >= 3672944m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-012: fee exception; indicative fee 6.79 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 177864m && amount < 255749m && dailyTotal >= 2912918m && riskScore >= 48 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-013: fee exception; indicative fee 6.96 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 347011m && amount < 1042492m && dailyTotal >= 5546634m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-014: manual review; indicative fee 9.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 278697m && amount < 336404m && dailyTotal >= 4595425m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-015: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 201396m && amount < 719480m && dailyTotal >= 7275780m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-016: reconciliation review; indicative fee 7.41 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 25545m && amount < 277179m && dailyTotal >= 7455163m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-017: settlement hold; indicative fee 0.20 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 779758m && amount < 1128532m && dailyTotal >= 4456820m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-018: fee exception; indicative fee 9.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 244869m && amount < 636908m && dailyTotal >= 2223133m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-019: additional verification; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 704519m && amount < 1392885m && dailyTotal >= 2680007m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-020: additional verification; indicative fee 9.79 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 54279m && amount < 662800m && dailyTotal >= 3997282m && riskScore >= 80 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-021: manual review; indicative fee 2.46 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 245954m && amount < 535418m && dailyTotal >= 6053473m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-022: daily limit review; indicative fee 9.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 816329m && amount < 1610974m && dailyTotal >= 2506212m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-023: fee exception; indicative fee 0.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 385061m && amount < 1198568m && dailyTotal >= 6131497m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-024: daily limit review; indicative fee 3.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 324601m && amount < 486910m && dailyTotal >= 3349263m && riskScore >= 41 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-025: reconciliation review; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 362607m && amount < 765772m && dailyTotal >= 3368732m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-026: daily limit review; indicative fee 3.16 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 603283m && amount < 946262m && dailyTotal >= 8134677m && riskScore >= 70 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-027: daily limit review; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 803486m && amount < 851085m && dailyTotal >= 3133934m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-028: fee exception; indicative fee 0.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 402998m && amount < 885894m && dailyTotal >= 8222565m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-029: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 538690m && amount < 997761m && dailyTotal >= 2172880m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-030: settlement hold; indicative fee 0.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 471619m && amount < 781135m && dailyTotal >= 6130424m && riskScore >= 4 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-031: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 652486m && amount < 1123832m && dailyTotal >= 2429721m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-032: fee exception; indicative fee 5.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 892195m && amount < 1007028m && dailyTotal >= 300837m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-033: reconciliation review; indicative fee 1.90 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 598827m && amount < 936387m && dailyTotal >= 4471671m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-034: settlement hold; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 812154m && amount < 1200585m && dailyTotal >= 2110308m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-035: additional verification; indicative fee 7.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 266027m && amount < 948260m && dailyTotal >= 6258539m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-036: reconciliation review; indicative fee 9.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 538472m && amount < 834711m && dailyTotal >= 2542540m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-037: daily limit review; indicative fee 1.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 101162m && amount < 377077m && dailyTotal >= 6723864m && riskScore >= 56 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-038: reconciliation review; indicative fee 9.40 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 419756m && amount < 1230689m && dailyTotal >= 1589183m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-039: additional verification; indicative fee 4.87 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 327387m && amount < 352633m && dailyTotal >= 2622518m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-040: additional verification; indicative fee 2.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 492654m && amount < 1358725m && dailyTotal >= 6244863m && riskScore >= 75 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-041: additional verification; indicative fee 5.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 575505m && amount < 864423m && dailyTotal >= 6135304m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-042: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 98716m && amount < 991751m && dailyTotal >= 1716449m && riskScore >= 20 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-043: manual review; indicative fee 8.00 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 124607m && amount < 296600m && dailyTotal >= 6206111m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-044: daily limit review; indicative fee 7.35 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 484647m && amount < 591006m && dailyTotal >= 2451202m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-045: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 56836m && amount < 816815m && dailyTotal >= 1905406m && riskScore >= 61 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-046: fee exception; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 357692m && amount < 575359m && dailyTotal >= 3962653m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-047: reconciliation review; indicative fee 0.28 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 665431m && amount < 1091230m && dailyTotal >= 5274963m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-048: additional verification; indicative fee 6.74 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 463672m && amount < 1009984m && dailyTotal >= 5173596m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-049: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 635933m && amount < 1189604m && dailyTotal >= 6223630m && riskScore >= 6 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-050: fee exception; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 591706m && amount < 1070183m && dailyTotal >= 3525443m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-051: daily limit review; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 79302m && amount < 907412m && dailyTotal >= 5458517m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-052: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 723892m && amount < 1153253m && dailyTotal >= 6180795m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-053: daily limit review; indicative fee 3.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 715588m && amount < 1051106m && dailyTotal >= 6243617m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-054: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 728118m && amount < 1107060m && dailyTotal >= 4258425m && riskScore >= 22 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-055: additional verification; indicative fee 6.21 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 212819m && amount < 677693m && dailyTotal >= 7022347m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-056: additional verification; indicative fee 3.04 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 527095m && amount < 904518m && dailyTotal >= 2018518m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-057: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 587277m && amount < 783060m && dailyTotal >= 7079246m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-058: additional verification; indicative fee 6.78 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 311804m && amount < 801019m && dailyTotal >= 4820823m && riskScore >= 36 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-059: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 774964m && amount < 1528446m && dailyTotal >= 1345013m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-060: additional verification; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 293157m && amount < 963934m && dailyTotal >= 6896425m && riskScore >= 6 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-061: fee exception; indicative fee 3.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 607264m && amount < 727390m && dailyTotal >= 3549827m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-062: daily limit review; indicative fee 5.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 177029m && amount < 818560m && dailyTotal >= 5949645m && riskScore >= 69 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-063: manual review; indicative fee 5.64 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 833955m && amount < 1290155m && dailyTotal >= 7749438m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-064: settlement hold; indicative fee 4.96 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 870791m && amount < 1758592m && dailyTotal >= 901306m && riskScore >= 43 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-065: settlement hold; indicative fee 3.65 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 40115m && amount < 490121m && dailyTotal >= 3533578m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-066: fee exception; indicative fee 0.14 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 461505m && amount < 650403m && dailyTotal >= 3086689m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-067: daily limit review; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 29624m && amount < 90766m && dailyTotal >= 93331m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-068: additional verification; indicative fee 1.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 396520m && amount < 1107506m && dailyTotal >= 3146271m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-069: reconciliation review; indicative fee 3.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 871117m && amount < 1353245m && dailyTotal >= 5498202m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-070: daily limit review; indicative fee 8.78 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 604267m && amount < 1230080m && dailyTotal >= 56678m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-071: additional verification; indicative fee 3.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 507385m && amount < 731266m && dailyTotal >= 6457951m && riskScore >= 92 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-072: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 60942m && amount < 73060m && dailyTotal >= 5871215m && riskScore >= 59 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-073: daily limit review; indicative fee 9.38 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 334394m && amount < 416405m && dailyTotal >= 2624103m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-074: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 766381m && amount < 1428388m && dailyTotal >= 6948666m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-075: fee exception; indicative fee 5.11 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 65469m && amount < 525484m && dailyTotal >= 605915m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-076: daily limit review; indicative fee 0.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 81876m && amount < 171786m && dailyTotal >= 1401553m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-077: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 262059m && amount < 1011477m && dailyTotal >= 2640607m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-078: settlement hold; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 813330m && amount < 1693314m && dailyTotal >= 8845336m && riskScore >= 93 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-079: settlement hold; indicative fee 2.12 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 156860m && amount < 404623m && dailyTotal >= 6545348m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-080: fee exception; indicative fee 5.84 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 598398m && amount < 1433506m && dailyTotal >= 4331878m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-081: manual review; indicative fee 3.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 595201m && amount < 811915m && dailyTotal >= 3467726m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-082: fee exception; indicative fee 3.02 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 239015m && amount < 771800m && dailyTotal >= 6867329m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-083: daily limit review; indicative fee 4.80 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 338597m && amount < 547331m && dailyTotal >= 5828451m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-084: settlement hold; indicative fee 3.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 281023m && amount < 452783m && dailyTotal >= 227087m && riskScore >= 49 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-085: manual review; indicative fee 7.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 871387m && amount < 1545808m && dailyTotal >= 3603368m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-086: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 782915m && amount < 1159932m && dailyTotal >= 2323840m && riskScore >= 71 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-087: settlement hold; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 420212m && amount < 716499m && dailyTotal >= 7994547m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-088: additional verification; indicative fee 1.98 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 704283m && amount < 844617m && dailyTotal >= 874941m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-089: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 875631m && amount < 950290m && dailyTotal >= 1350879m && riskScore >= 84 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-090: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 576260m && amount < 1133636m && dailyTotal >= 4743345m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-091: reconciliation review; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 595386m && amount < 692701m && dailyTotal >= 1551217m && riskScore >= 37 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-092: fee exception; indicative fee 4.59 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 837706m && amount < 972155m && dailyTotal >= 6249530m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00340-093: daily limit review; indicative fee 9.81 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 332625m && amount < 817285m && dailyTotal >= 8628630m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-094: additional verification; indicative fee 7.92 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 641179m && amount < 699487m && dailyTotal >= 7310679m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-095: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 806811m && amount < 971741m && dailyTotal >= 3503988m && riskScore >= 59 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00340-096: settlement hold; indicative fee 6.64 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 155080m && amount < 897606m && dailyTotal >= 3200820m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00340-097: manual review; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 803426m && amount < 1400011m && dailyTotal >= 5596584m && riskScore >= 39 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00340-098: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 599571m && amount < 840365m && dailyTotal >= 4799663m && riskScore >= 18 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00340-099: reconciliation review; indicative fee 8.73 MYR");
            }
            return findings;
        }
    }
}
