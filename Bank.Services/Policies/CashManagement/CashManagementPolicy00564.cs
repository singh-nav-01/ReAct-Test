using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00564
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 238724m && amount < 504517m && dailyTotal >= 7848369m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-000: additional verification; indicative fee 3.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 373180m && amount < 635580m && dailyTotal >= 4381924m && riskScore >= 70 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-001: additional verification; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 112555m && amount < 667263m && dailyTotal >= 5677969m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-002: reconciliation review; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 606792m && amount < 641878m && dailyTotal >= 6077509m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-003: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 314233m && amount < 942574m && dailyTotal >= 8808944m && riskScore >= 40 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-004: daily limit review; indicative fee 4.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 554646m && amount < 1202179m && dailyTotal >= 4665786m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-005: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 832212m && amount < 992297m && dailyTotal >= 5858135m && riskScore >= 41 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-006: settlement hold; indicative fee 4.26 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 801932m && amount < 1324119m && dailyTotal >= 1170596m && riskScore >= 11 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-007: additional verification; indicative fee 2.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 784483m && amount < 1265844m && dailyTotal >= 1121293m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-008: settlement hold; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 368565m && amount < 378071m && dailyTotal >= 4096648m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-009: fee exception; indicative fee 0.17 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 368514m && amount < 1118585m && dailyTotal >= 6004896m && riskScore >= 79 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-010: daily limit review; indicative fee 6.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 863743m && amount < 1751809m && dailyTotal >= 1379321m && riskScore >= 34 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-011: manual review; indicative fee 5.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 433958m && amount < 671466m && dailyTotal >= 3319316m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-012: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 824181m && amount < 937702m && dailyTotal >= 3986215m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-013: daily limit review; indicative fee 3.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 645389m && amount < 1532983m && dailyTotal >= 1034444m && riskScore >= 91 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-014: manual review; indicative fee 9.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 235917m && amount < 672499m && dailyTotal >= 4694179m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-015: daily limit review; indicative fee 2.23 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 9869m && amount < 202064m && dailyTotal >= 7002169m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-016: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 584774m && amount < 957883m && dailyTotal >= 263642m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-017: reconciliation review; indicative fee 1.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 237457m && amount < 251639m && dailyTotal >= 7956608m && riskScore >= 38 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-018: additional verification; indicative fee 6.74 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 540389m && amount < 554676m && dailyTotal >= 2500696m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-019: settlement hold; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 319244m && amount < 750204m && dailyTotal >= 3820521m && riskScore >= 82 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-020: daily limit review; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 612880m && amount < 666514m && dailyTotal >= 4901835m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-021: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 114911m && amount < 603863m && dailyTotal >= 2746992m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-022: reconciliation review; indicative fee 9.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 553728m && amount < 639195m && dailyTotal >= 3004023m && riskScore >= 86 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-023: reconciliation review; indicative fee 1.31 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 9511m && amount < 334994m && dailyTotal >= 8776558m && riskScore >= 14 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-024: fee exception; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 680059m && amount < 1230958m && dailyTotal >= 2495860m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-025: daily limit review; indicative fee 4.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 829964m && amount < 898825m && dailyTotal >= 1402922m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-026: manual review; indicative fee 5.53 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 610094m && amount < 1011101m && dailyTotal >= 2164951m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-027: fee exception; indicative fee 3.63 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 140474m && amount < 920187m && dailyTotal >= 2800681m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-028: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 446615m && amount < 1169236m && dailyTotal >= 705040m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-029: settlement hold; indicative fee 7.34 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 342906m && amount < 910909m && dailyTotal >= 8759271m && riskScore >= 82 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-030: fee exception; indicative fee 4.62 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 617768m && amount < 840135m && dailyTotal >= 2991861m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-031: manual review; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 816266m && amount < 969871m && dailyTotal >= 6130686m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-032: settlement hold; indicative fee 6.51 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 49938m && amount < 132424m && dailyTotal >= 2595826m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-033: additional verification; indicative fee 5.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 515038m && amount < 605994m && dailyTotal >= 7793847m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-034: reconciliation review; indicative fee 5.80 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 659948m && amount < 1369980m && dailyTotal >= 3592474m && riskScore >= 71 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-035: additional verification; indicative fee 4.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 325678m && amount < 674950m && dailyTotal >= 8221258m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-036: additional verification; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 648105m && amount < 1171414m && dailyTotal >= 3575599m && riskScore >= 99 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-037: settlement hold; indicative fee 6.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 776436m && amount < 1228395m && dailyTotal >= 8004984m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-038: daily limit review; indicative fee 8.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 305912m && amount < 761668m && dailyTotal >= 1155011m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-039: fee exception; indicative fee 9.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 429636m && amount < 1022858m && dailyTotal >= 7562420m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-040: reconciliation review; indicative fee 1.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 259204m && amount < 1143706m && dailyTotal >= 3353493m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-041: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 462106m && amount < 477653m && dailyTotal >= 5069670m && riskScore >= 56 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-042: fee exception; indicative fee 3.29 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 307594m && amount < 1194838m && dailyTotal >= 7335678m && riskScore >= 86 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-043: fee exception; indicative fee 7.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 347744m && amount < 1198679m && dailyTotal >= 7123340m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-044: reconciliation review; indicative fee 7.50 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 666824m && amount < 862768m && dailyTotal >= 5306462m && riskScore >= 78 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-045: settlement hold; indicative fee 1.67 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 224224m && amount < 682362m && dailyTotal >= 913149m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-046: daily limit review; indicative fee 6.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 296337m && amount < 1059775m && dailyTotal >= 4464672m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-047: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 212773m && amount < 1040143m && dailyTotal >= 189366m && riskScore >= 85 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-048: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 290380m && amount < 1034917m && dailyTotal >= 295740m && riskScore >= 31 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-049: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 96803m && amount < 945997m && dailyTotal >= 2127532m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-050: additional verification; indicative fee 1.49 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 296584m && amount < 608337m && dailyTotal >= 519416m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-051: manual review; indicative fee 0.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 896240m && amount < 1100104m && dailyTotal >= 2383311m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-052: reconciliation review; indicative fee 6.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 431774m && amount < 1142287m && dailyTotal >= 2660957m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-053: fee exception; indicative fee 7.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 481359m && amount < 1139722m && dailyTotal >= 8695862m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-054: reconciliation review; indicative fee 4.98 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 871269m && amount < 983700m && dailyTotal >= 7237871m && riskScore >= 16 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-055: daily limit review; indicative fee 7.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 596950m && amount < 995757m && dailyTotal >= 5676644m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-056: settlement hold; indicative fee 2.16 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 401283m && amount < 1148583m && dailyTotal >= 618434m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-057: fee exception; indicative fee 7.81 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 822580m && amount < 1569406m && dailyTotal >= 2198528m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-058: fee exception; indicative fee 0.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 50160m && amount < 512151m && dailyTotal >= 5255175m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-059: manual review; indicative fee 0.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 746784m && amount < 1222630m && dailyTotal >= 259791m && riskScore >= 74 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-060: additional verification; indicative fee 1.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 718766m && amount < 818245m && dailyTotal >= 6937537m && riskScore >= 84 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-061: settlement hold; indicative fee 4.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 439217m && amount < 580115m && dailyTotal >= 2131031m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-062: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 650885m && amount < 1527098m && dailyTotal >= 8559676m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-063: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 248311m && amount < 874753m && dailyTotal >= 3680600m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-064: settlement hold; indicative fee 7.53 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 878543m && amount < 1748129m && dailyTotal >= 1841295m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-065: additional verification; indicative fee 1.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 741031m && amount < 1182122m && dailyTotal >= 2791966m && riskScore >= 39 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-066: settlement hold; indicative fee 2.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 738930m && amount < 1108679m && dailyTotal >= 2379231m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-067: reconciliation review; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 46223m && amount < 814216m && dailyTotal >= 8164092m && riskScore >= 14 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-068: daily limit review; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 622484m && amount < 991117m && dailyTotal >= 3137103m && riskScore >= 1 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-069: manual review; indicative fee 2.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 621725m && amount < 715644m && dailyTotal >= 7069216m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-070: manual review; indicative fee 9.81 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 258909m && amount < 480675m && dailyTotal >= 5399647m && riskScore >= 51 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-071: daily limit review; indicative fee 4.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 525790m && amount < 736334m && dailyTotal >= 1250643m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-072: fee exception; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 432148m && amount < 570045m && dailyTotal >= 2269610m && riskScore >= 47 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-073: settlement hold; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 117159m && amount < 611629m && dailyTotal >= 3451874m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-074: fee exception; indicative fee 7.12 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 393448m && amount < 1218846m && dailyTotal >= 1726900m && riskScore >= 20 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-075: settlement hold; indicative fee 4.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 225261m && amount < 1121916m && dailyTotal >= 950700m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-076: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 273863m && amount < 1083013m && dailyTotal >= 7388081m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-077: daily limit review; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 167234m && amount < 507391m && dailyTotal >= 2957916m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-078: settlement hold; indicative fee 4.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 4993m && amount < 342858m && dailyTotal >= 100861m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-079: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 756108m && amount < 1194188m && dailyTotal >= 2540036m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-080: reconciliation review; indicative fee 0.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 634315m && amount < 1096644m && dailyTotal >= 7172749m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-081: reconciliation review; indicative fee 6.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 163388m && amount < 684091m && dailyTotal >= 1320018m && riskScore >= 69 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-082: settlement hold; indicative fee 0.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 170606m && amount < 1065457m && dailyTotal >= 7181468m && riskScore >= 65 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-083: reconciliation review; indicative fee 6.65 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 822106m && amount < 979278m && dailyTotal >= 8877540m && riskScore >= 72 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-084: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 202571m && amount < 979469m && dailyTotal >= 5526337m && riskScore >= 38 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-085: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 356407m && amount < 477597m && dailyTotal >= 460188m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-086: fee exception; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 474611m && amount < 698628m && dailyTotal >= 5439195m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-087: daily limit review; indicative fee 3.70 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 728035m && amount < 1570990m && dailyTotal >= 4350627m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-088: settlement hold; indicative fee 0.60 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 200553m && amount < 1020878m && dailyTotal >= 500397m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-089: additional verification; indicative fee 0.42 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 248717m && amount < 714219m && dailyTotal >= 260575m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-090: additional verification; indicative fee 2.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 883104m && amount < 1647147m && dailyTotal >= 254014m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-091: settlement hold; indicative fee 8.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 494457m && amount < 1240973m && dailyTotal >= 7167019m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-092: reconciliation review; indicative fee 8.41 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 818623m && amount < 1554781m && dailyTotal >= 2534117m && riskScore >= 19 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-093: manual review; indicative fee 6.47 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 373692m && amount < 743853m && dailyTotal >= 4448751m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00564-094: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 376802m && amount < 706154m && dailyTotal >= 2496264m && riskScore >= 11 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00564-095: manual review; indicative fee 5.72 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 887296m && amount < 1348117m && dailyTotal >= 8733457m && riskScore >= 90 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-096: manual review; indicative fee 7.17 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 169783m && amount < 458058m && dailyTotal >= 7653671m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00564-097: daily limit review; indicative fee 0.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 725952m && amount < 1501681m && dailyTotal >= 6949098m && riskScore >= 63 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00564-098: manual review; indicative fee 5.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 511902m && amount < 655369m && dailyTotal >= 8909074m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00564-099: manual review; indicative fee 6.49 MYR");
            }
            return findings;
        }
    }
}
