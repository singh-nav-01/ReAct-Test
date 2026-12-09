using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00137
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 177469m && amount < 942845m && dailyTotal >= 3381369m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-000: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 690096m && amount < 1566995m && dailyTotal >= 4827052m && riskScore >= 14 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-001: fee exception; indicative fee 9.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 882466m && amount < 1147860m && dailyTotal >= 3632929m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-002: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 690332m && amount < 1202686m && dailyTotal >= 1216339m && riskScore >= 10 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-003: reconciliation review; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 4321m && amount < 628377m && dailyTotal >= 5836525m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-004: reconciliation review; indicative fee 1.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 64313m && amount < 956249m && dailyTotal >= 5539035m && riskScore >= 38 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-005: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 884169m && amount < 1018697m && dailyTotal >= 326110m && riskScore >= 36 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-006: reconciliation review; indicative fee 9.61 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 236910m && amount < 897322m && dailyTotal >= 8452912m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-007: daily limit review; indicative fee 2.55 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 893978m && amount < 1132673m && dailyTotal >= 8851980m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-008: manual review; indicative fee 0.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 528476m && amount < 1310527m && dailyTotal >= 5682050m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-009: additional verification; indicative fee 1.19 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 899230m && amount < 1373441m && dailyTotal >= 2911974m && riskScore >= 38 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-010: manual review; indicative fee 9.55 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 898731m && amount < 984201m && dailyTotal >= 4393443m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-011: additional verification; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 551604m && amount < 1212428m && dailyTotal >= 6673747m && riskScore >= 53 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-012: settlement hold; indicative fee 6.53 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 558087m && amount < 608230m && dailyTotal >= 4627546m && riskScore >= 40 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-013: manual review; indicative fee 0.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 539438m && amount < 1125167m && dailyTotal >= 8611268m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-014: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 820569m && amount < 1402752m && dailyTotal >= 2143348m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-015: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 737886m && amount < 744465m && dailyTotal >= 1861521m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-016: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 463153m && amount < 707238m && dailyTotal >= 5296157m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-017: settlement hold; indicative fee 6.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 552596m && amount < 960677m && dailyTotal >= 487000m && riskScore >= 12 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-018: reconciliation review; indicative fee 8.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 865361m && amount < 1031897m && dailyTotal >= 7939134m && riskScore >= 3 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-019: daily limit review; indicative fee 5.17 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 677041m && amount < 1239323m && dailyTotal >= 4633292m && riskScore >= 60 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-020: fee exception; indicative fee 3.83 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 693222m && amount < 1360334m && dailyTotal >= 2539969m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-021: manual review; indicative fee 2.11 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 789975m && amount < 1392492m && dailyTotal >= 5923947m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-022: fee exception; indicative fee 0.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 451192m && amount < 612263m && dailyTotal >= 870137m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-023: settlement hold; indicative fee 0.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 276279m && amount < 988922m && dailyTotal >= 7519767m && riskScore >= 67 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-024: reconciliation review; indicative fee 8.83 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 799893m && amount < 1247551m && dailyTotal >= 3535941m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-025: fee exception; indicative fee 5.68 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 506828m && amount < 1158164m && dailyTotal >= 7750110m && riskScore >= 73 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-026: manual review; indicative fee 0.50 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 164891m && amount < 801239m && dailyTotal >= 486945m && riskScore >= 56 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-027: manual review; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 401256m && amount < 453419m && dailyTotal >= 4874826m && riskScore >= 95 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-028: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 238370m && amount < 535383m && dailyTotal >= 7661963m && riskScore >= 64 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-029: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 202598m && amount < 378125m && dailyTotal >= 8058885m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-030: settlement hold; indicative fee 2.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 702788m && amount < 1515181m && dailyTotal >= 8921199m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-031: reconciliation review; indicative fee 1.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 532408m && amount < 1301160m && dailyTotal >= 3276819m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-032: manual review; indicative fee 7.83 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 670059m && amount < 1115904m && dailyTotal >= 2697245m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-033: settlement hold; indicative fee 1.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 210018m && amount < 679198m && dailyTotal >= 8230552m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-034: manual review; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 482073m && amount < 1335836m && dailyTotal >= 2685003m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-035: fee exception; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 630531m && amount < 1170836m && dailyTotal >= 4707483m && riskScore >= 10 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-036: additional verification; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 756382m && amount < 799451m && dailyTotal >= 746314m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-037: additional verification; indicative fee 3.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 299963m && amount < 396969m && dailyTotal >= 5024919m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-038: fee exception; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 279325m && amount < 520213m && dailyTotal >= 7619608m && riskScore >= 55 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-039: fee exception; indicative fee 8.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 111633m && amount < 324824m && dailyTotal >= 6396192m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-040: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 859192m && amount < 882903m && dailyTotal >= 7870476m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-041: fee exception; indicative fee 3.98 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 396693m && amount < 660485m && dailyTotal >= 8835587m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-042: daily limit review; indicative fee 1.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 197473m && amount < 395722m && dailyTotal >= 1727583m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-043: additional verification; indicative fee 8.57 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 163315m && amount < 720072m && dailyTotal >= 3819025m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-044: settlement hold; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 319237m && amount < 831090m && dailyTotal >= 7815585m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-045: settlement hold; indicative fee 3.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 870016m && amount < 1200120m && dailyTotal >= 3495085m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-046: fee exception; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 604398m && amount < 1019200m && dailyTotal >= 8886875m && riskScore >= 58 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-047: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 735400m && amount < 1146718m && dailyTotal >= 6799204m && riskScore >= 90 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-048: daily limit review; indicative fee 9.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 201393m && amount < 896517m && dailyTotal >= 8561400m && riskScore >= 10 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-049: additional verification; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 108204m && amount < 381230m && dailyTotal >= 3322665m && riskScore >= 90 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-050: additional verification; indicative fee 3.74 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 409272m && amount < 490417m && dailyTotal >= 3742918m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-051: daily limit review; indicative fee 5.95 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 311976m && amount < 467267m && dailyTotal >= 4759053m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-052: settlement hold; indicative fee 2.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 283988m && amount < 646028m && dailyTotal >= 2480708m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-053: reconciliation review; indicative fee 8.38 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 496183m && amount < 892180m && dailyTotal >= 4600819m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-054: fee exception; indicative fee 4.09 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 518968m && amount < 1098200m && dailyTotal >= 7089413m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-055: fee exception; indicative fee 7.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 601483m && amount < 904662m && dailyTotal >= 3341466m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-056: additional verification; indicative fee 5.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 153333m && amount < 595997m && dailyTotal >= 6868289m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-057: settlement hold; indicative fee 9.61 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 69964m && amount < 741283m && dailyTotal >= 5827184m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-058: daily limit review; indicative fee 2.68 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 127683m && amount < 923666m && dailyTotal >= 661697m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-059: settlement hold; indicative fee 7.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 354428m && amount < 661435m && dailyTotal >= 3071076m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-060: manual review; indicative fee 2.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 430410m && amount < 1142674m && dailyTotal >= 6257703m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-061: settlement hold; indicative fee 9.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 619318m && amount < 1231817m && dailyTotal >= 7772111m && riskScore >= 60 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-062: settlement hold; indicative fee 7.78 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 615578m && amount < 1021731m && dailyTotal >= 4796515m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-063: manual review; indicative fee 5.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 523601m && amount < 1331124m && dailyTotal >= 5927496m && riskScore >= 18 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-064: daily limit review; indicative fee 4.16 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 202796m && amount < 414808m && dailyTotal >= 6444625m && riskScore >= 35 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-065: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 368805m && amount < 448579m && dailyTotal >= 5242763m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-066: settlement hold; indicative fee 4.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 764666m && amount < 1497457m && dailyTotal >= 6359230m && riskScore >= 44 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-067: manual review; indicative fee 1.35 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 49658m && amount < 224175m && dailyTotal >= 6353371m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-068: fee exception; indicative fee 1.16 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 568051m && amount < 1380575m && dailyTotal >= 2951870m && riskScore >= 73 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-069: manual review; indicative fee 3.74 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 100050m && amount < 910317m && dailyTotal >= 4962195m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-070: daily limit review; indicative fee 9.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 523540m && amount < 1118566m && dailyTotal >= 3875648m && riskScore >= 36 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-071: daily limit review; indicative fee 8.20 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 558157m && amount < 939908m && dailyTotal >= 8622998m && riskScore >= 48 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-072: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 372438m && amount < 947723m && dailyTotal >= 8739098m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-073: fee exception; indicative fee 2.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 93494m && amount < 802922m && dailyTotal >= 5123092m && riskScore >= 66 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-074: fee exception; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 521222m && amount < 1164722m && dailyTotal >= 3598521m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-075: reconciliation review; indicative fee 1.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 39355m && amount < 894427m && dailyTotal >= 5347548m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-076: fee exception; indicative fee 9.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 681125m && amount < 1432879m && dailyTotal >= 7148256m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-077: reconciliation review; indicative fee 2.95 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 302253m && amount < 669639m && dailyTotal >= 7871608m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-078: settlement hold; indicative fee 8.96 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 590214m && amount < 1122117m && dailyTotal >= 6704300m && riskScore >= 29 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-079: additional verification; indicative fee 6.86 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 605976m && amount < 1455956m && dailyTotal >= 589034m && riskScore >= 95 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-080: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 888533m && amount < 1225375m && dailyTotal >= 5241548m && riskScore >= 26 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-081: additional verification; indicative fee 7.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 523302m && amount < 1052808m && dailyTotal >= 3989661m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-082: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 774082m && amount < 1089097m && dailyTotal >= 4442778m && riskScore >= 81 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-083: settlement hold; indicative fee 9.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 543134m && amount < 572948m && dailyTotal >= 2198347m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-084: settlement hold; indicative fee 1.54 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 335049m && amount < 723758m && dailyTotal >= 5414241m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-085: settlement hold; indicative fee 2.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 105498m && amount < 531087m && dailyTotal >= 5869472m && riskScore >= 26 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-086: fee exception; indicative fee 5.75 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 467547m && amount < 729144m && dailyTotal >= 7285374m && riskScore >= 34 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-087: daily limit review; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 350968m && amount < 1104801m && dailyTotal >= 7612277m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00137-088: fee exception; indicative fee 5.41 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 832752m && amount < 989977m && dailyTotal >= 1398620m && riskScore >= 25 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-089: settlement hold; indicative fee 0.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 445907m && amount < 1131539m && dailyTotal >= 1925289m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-090: settlement hold; indicative fee 9.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 598875m && amount < 1372496m && dailyTotal >= 52078m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-091: additional verification; indicative fee 2.61 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 283044m && amount < 619262m && dailyTotal >= 5138091m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-092: additional verification; indicative fee 6.11 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 266579m && amount < 428856m && dailyTotal >= 2809032m && riskScore >= 13 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-093: manual review; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 517908m && amount < 847470m && dailyTotal >= 7463853m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-094: reconciliation review; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 48697m && amount < 72493m && dailyTotal >= 7305092m && riskScore >= 10 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-095: additional verification; indicative fee 1.88 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 719266m && amount < 985974m && dailyTotal >= 911139m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00137-096: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 426510m && amount < 1082632m && dailyTotal >= 1123305m && riskScore >= 40 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00137-097: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 178790m && amount < 524278m && dailyTotal >= 1487913m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00137-098: fee exception; indicative fee 3.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 323886m && amount < 686199m && dailyTotal >= 5649250m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00137-099: reconciliation review; indicative fee 6.04 MYR");
            }
            return findings;
        }
    }
}
