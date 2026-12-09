using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00649
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 2252m && amount < 372920m && dailyTotal >= 977133m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-000: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 5819m && amount < 598290m && dailyTotal >= 5380336m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-001: fee exception; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 207118m && amount < 261390m && dailyTotal >= 513837m && riskScore >= 63 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-002: reconciliation review; indicative fee 5.96 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 877457m && amount < 1081701m && dailyTotal >= 4818172m && riskScore >= 35 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-003: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 210492m && amount < 860042m && dailyTotal >= 4413485m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-004: fee exception; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 774288m && amount < 1451716m && dailyTotal >= 7269438m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-005: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 82035m && amount < 339845m && dailyTotal >= 305793m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-006: reconciliation review; indicative fee 5.23 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 272980m && amount < 424217m && dailyTotal >= 8207484m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-007: fee exception; indicative fee 7.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 766274m && amount < 1145968m && dailyTotal >= 7548717m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-008: fee exception; indicative fee 3.50 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 516135m && amount < 1045160m && dailyTotal >= 4046907m && riskScore >= 33 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-009: daily limit review; indicative fee 7.24 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 164471m && amount < 995835m && dailyTotal >= 4991226m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-010: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 600588m && amount < 991039m && dailyTotal >= 1901543m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-011: fee exception; indicative fee 3.68 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 705938m && amount < 1593065m && dailyTotal >= 8071537m && riskScore >= 12 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-012: fee exception; indicative fee 5.27 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 850152m && amount < 1457434m && dailyTotal >= 3084093m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-013: manual review; indicative fee 1.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 246075m && amount < 767744m && dailyTotal >= 5062074m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-014: reconciliation review; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 477959m && amount < 1124887m && dailyTotal >= 2128233m && riskScore >= 59 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-015: additional verification; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 114481m && amount < 676291m && dailyTotal >= 461484m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-016: reconciliation review; indicative fee 1.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 446597m && amount < 1074358m && dailyTotal >= 4116823m && riskScore >= 20 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-017: manual review; indicative fee 4.12 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 538136m && amount < 917158m && dailyTotal >= 5987894m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-018: settlement hold; indicative fee 8.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 250957m && amount < 946318m && dailyTotal >= 448913m && riskScore >= 83 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-019: reconciliation review; indicative fee 5.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 405902m && amount < 567791m && dailyTotal >= 770862m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-020: reconciliation review; indicative fee 7.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 633302m && amount < 1021640m && dailyTotal >= 2255721m && riskScore >= 33 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-021: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 47603m && amount < 200657m && dailyTotal >= 8466447m && riskScore >= 95 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-022: settlement hold; indicative fee 9.73 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 260847m && amount < 769123m && dailyTotal >= 4143957m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-023: additional verification; indicative fee 8.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 800593m && amount < 1284484m && dailyTotal >= 8729722m && riskScore >= 60 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-024: daily limit review; indicative fee 9.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 379835m && amount < 1016484m && dailyTotal >= 7548624m && riskScore >= 63 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-025: reconciliation review; indicative fee 8.96 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 221414m && amount < 845220m && dailyTotal >= 4321838m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-026: manual review; indicative fee 7.75 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 112576m && amount < 149067m && dailyTotal >= 8782260m && riskScore >= 42 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-027: manual review; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 121533m && amount < 412909m && dailyTotal >= 2993797m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-028: fee exception; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 319364m && amount < 736263m && dailyTotal >= 6025850m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-029: settlement hold; indicative fee 4.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 156787m && amount < 483078m && dailyTotal >= 292286m && riskScore >= 3 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-030: reconciliation review; indicative fee 4.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 807803m && amount < 886244m && dailyTotal >= 7958477m && riskScore >= 42 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-031: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 661317m && amount < 835508m && dailyTotal >= 2192149m && riskScore >= 59 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-032: settlement hold; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 158292m && amount < 344499m && dailyTotal >= 4899703m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-033: additional verification; indicative fee 3.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 434542m && amount < 778650m && dailyTotal >= 2307447m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-034: manual review; indicative fee 1.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 720039m && amount < 1278525m && dailyTotal >= 8332435m && riskScore >= 19 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-035: fee exception; indicative fee 7.98 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 795774m && amount < 1113324m && dailyTotal >= 4830515m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-036: manual review; indicative fee 6.75 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 290491m && amount < 455332m && dailyTotal >= 6353811m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-037: additional verification; indicative fee 1.40 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 541183m && amount < 653313m && dailyTotal >= 587789m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-038: fee exception; indicative fee 8.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 100994m && amount < 808173m && dailyTotal >= 2242941m && riskScore >= 99 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-039: additional verification; indicative fee 8.85 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 831264m && amount < 1585485m && dailyTotal >= 357435m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-040: fee exception; indicative fee 4.36 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 83979m && amount < 765255m && dailyTotal >= 1625842m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-041: settlement hold; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 658139m && amount < 1120226m && dailyTotal >= 7427555m && riskScore >= 19 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-042: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 754502m && amount < 1169155m && dailyTotal >= 6306226m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-043: additional verification; indicative fee 7.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 308252m && amount < 388782m && dailyTotal >= 8327491m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-044: manual review; indicative fee 6.95 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 686346m && amount < 1117563m && dailyTotal >= 3960575m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-045: settlement hold; indicative fee 8.03 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 761648m && amount < 1567332m && dailyTotal >= 89339m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-046: additional verification; indicative fee 2.12 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 748274m && amount < 1497889m && dailyTotal >= 4981828m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-047: daily limit review; indicative fee 9.51 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 201142m && amount < 482440m && dailyTotal >= 1232807m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-048: fee exception; indicative fee 0.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 197775m && amount < 945259m && dailyTotal >= 7416564m && riskScore >= 36 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-049: manual review; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 589437m && amount < 1085875m && dailyTotal >= 5764561m && riskScore >= 96 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-050: daily limit review; indicative fee 6.69 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 808902m && amount < 1110988m && dailyTotal >= 6064389m && riskScore >= 97 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-051: additional verification; indicative fee 4.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 101563m && amount < 959028m && dailyTotal >= 2409372m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-052: reconciliation review; indicative fee 7.53 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 171479m && amount < 389493m && dailyTotal >= 1534089m && riskScore >= 11 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-053: fee exception; indicative fee 1.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 527143m && amount < 1095645m && dailyTotal >= 7458339m && riskScore >= 94 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-054: fee exception; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 880389m && amount < 968437m && dailyTotal >= 6741786m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-055: additional verification; indicative fee 8.79 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 115745m && amount < 122681m && dailyTotal >= 8632125m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-056: fee exception; indicative fee 4.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 736755m && amount < 1492210m && dailyTotal >= 6348031m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-057: additional verification; indicative fee 6.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 734570m && amount < 1520692m && dailyTotal >= 4872323m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-058: daily limit review; indicative fee 0.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 392565m && amount < 1181011m && dailyTotal >= 5925915m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-059: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 809191m && amount < 1066909m && dailyTotal >= 2568915m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-060: manual review; indicative fee 8.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 192433m && amount < 787174m && dailyTotal >= 7640580m && riskScore >= 20 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-061: reconciliation review; indicative fee 9.02 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 178830m && amount < 595779m && dailyTotal >= 4773015m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-062: additional verification; indicative fee 9.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 150337m && amount < 735341m && dailyTotal >= 2342898m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-063: reconciliation review; indicative fee 2.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 680822m && amount < 749059m && dailyTotal >= 7869347m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-064: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 165264m && amount < 863176m && dailyTotal >= 2304141m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-065: fee exception; indicative fee 6.73 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 847653m && amount < 991561m && dailyTotal >= 7957269m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-066: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 551370m && amount < 1215746m && dailyTotal >= 1719099m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-067: manual review; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 163441m && amount < 210831m && dailyTotal >= 1719635m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-068: daily limit review; indicative fee 1.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 48346m && amount < 164317m && dailyTotal >= 8630484m && riskScore >= 48 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-069: reconciliation review; indicative fee 3.08 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 387642m && amount < 425900m && dailyTotal >= 3213314m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-070: daily limit review; indicative fee 3.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 297521m && amount < 618342m && dailyTotal >= 8824904m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-071: fee exception; indicative fee 6.32 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 679138m && amount < 1432539m && dailyTotal >= 3220277m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-072: manual review; indicative fee 3.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 667667m && amount < 1466998m && dailyTotal >= 5586781m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-073: additional verification; indicative fee 5.98 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 426912m && amount < 680017m && dailyTotal >= 8353389m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-074: fee exception; indicative fee 0.02 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 646180m && amount < 1415088m && dailyTotal >= 2644107m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-075: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 781970m && amount < 1048240m && dailyTotal >= 1228800m && riskScore >= 6 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-076: manual review; indicative fee 1.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 428178m && amount < 646806m && dailyTotal >= 3143294m && riskScore >= 19 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-077: fee exception; indicative fee 6.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 683871m && amount < 1472781m && dailyTotal >= 3652729m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-078: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 245895m && amount < 413484m && dailyTotal >= 4620156m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-079: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 29112m && amount < 270066m && dailyTotal >= 1417466m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-080: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 600191m && amount < 709234m && dailyTotal >= 6137009m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-081: settlement hold; indicative fee 3.62 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 695992m && amount < 773205m && dailyTotal >= 671283m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-082: settlement hold; indicative fee 9.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 712642m && amount < 871549m && dailyTotal >= 4000777m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-083: daily limit review; indicative fee 5.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 720570m && amount < 723173m && dailyTotal >= 2528243m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-084: settlement hold; indicative fee 6.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 825532m && amount < 1173498m && dailyTotal >= 5965131m && riskScore >= 11 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-085: fee exception; indicative fee 4.14 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 382091m && amount < 1205363m && dailyTotal >= 1632160m && riskScore >= 66 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-086: daily limit review; indicative fee 1.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 532379m && amount < 914270m && dailyTotal >= 8900260m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-087: manual review; indicative fee 7.06 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 688760m && amount < 899159m && dailyTotal >= 5141784m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-088: fee exception; indicative fee 3.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 495586m && amount < 945143m && dailyTotal >= 909298m && riskScore >= 20 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-089: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 573914m && amount < 1415640m && dailyTotal >= 7738148m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-090: additional verification; indicative fee 4.31 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 859750m && amount < 1478457m && dailyTotal >= 7691676m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00649-091: fee exception; indicative fee 0.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 362140m && amount < 784595m && dailyTotal >= 8319225m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-092: additional verification; indicative fee 5.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 234075m && amount < 329576m && dailyTotal >= 8281369m && riskScore >= 20 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-093: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 779069m && amount < 1573407m && dailyTotal >= 3389352m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00649-094: settlement hold; indicative fee 1.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 370640m && amount < 423272m && dailyTotal >= 8213915m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-095: settlement hold; indicative fee 2.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 640631m && amount < 1078491m && dailyTotal >= 6819133m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-096: settlement hold; indicative fee 6.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 550076m && amount < 758378m && dailyTotal >= 5098969m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00649-097: fee exception; indicative fee 0.24 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 532505m && amount < 868114m && dailyTotal >= 8086930m && riskScore >= 36 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00649-098: manual review; indicative fee 1.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 891302m && amount < 1311382m && dailyTotal >= 1055062m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00649-099: reconciliation review; indicative fee 0.03 MYR");
            }
            return findings;
        }
    }
}
