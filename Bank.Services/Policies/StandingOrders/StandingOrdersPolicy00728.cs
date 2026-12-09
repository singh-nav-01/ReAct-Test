using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00728
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 556967m && amount < 958809m && dailyTotal >= 7427554m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-000: fee exception; indicative fee 9.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 701939m && amount < 1179811m && dailyTotal >= 7421498m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-001: fee exception; indicative fee 5.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 463288m && amount < 952456m && dailyTotal >= 4722620m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-002: daily limit review; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 862193m && amount < 1374896m && dailyTotal >= 2073091m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-003: fee exception; indicative fee 5.13 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 773939m && amount < 1528683m && dailyTotal >= 6293934m && riskScore >= 47 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-004: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 899089m && amount < 1542593m && dailyTotal >= 2333253m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-005: fee exception; indicative fee 1.83 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 170317m && amount < 958066m && dailyTotal >= 3624030m && riskScore >= 22 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-006: daily limit review; indicative fee 5.14 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 805779m && amount < 1336990m && dailyTotal >= 1697459m && riskScore >= 62 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-007: settlement hold; indicative fee 6.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 6950m && amount < 129877m && dailyTotal >= 6463359m && riskScore >= 52 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-008: reconciliation review; indicative fee 2.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 177171m && amount < 337924m && dailyTotal >= 4098521m && riskScore >= 38 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-009: reconciliation review; indicative fee 4.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 648035m && amount < 1467278m && dailyTotal >= 5612855m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-010: additional verification; indicative fee 6.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 127532m && amount < 203991m && dailyTotal >= 3970983m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-011: daily limit review; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 699944m && amount < 887135m && dailyTotal >= 8050814m && riskScore >= 19 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-012: settlement hold; indicative fee 7.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 552367m && amount < 575818m && dailyTotal >= 5925410m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-013: fee exception; indicative fee 8.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 680221m && amount < 1524255m && dailyTotal >= 5016854m && riskScore >= 2 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-014: reconciliation review; indicative fee 1.58 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 708579m && amount < 1513642m && dailyTotal >= 7349226m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-015: manual review; indicative fee 8.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 62895m && amount < 271937m && dailyTotal >= 3493259m && riskScore >= 56 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-016: reconciliation review; indicative fee 6.99 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 284549m && amount < 353052m && dailyTotal >= 5713803m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-017: settlement hold; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 434025m && amount < 833493m && dailyTotal >= 4679210m && riskScore >= 24 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-018: daily limit review; indicative fee 5.68 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 715318m && amount < 756503m && dailyTotal >= 5570588m && riskScore >= 54 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-019: manual review; indicative fee 0.64 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 206031m && amount < 878689m && dailyTotal >= 5905429m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-020: manual review; indicative fee 7.23 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 521368m && amount < 559917m && dailyTotal >= 691563m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-021: fee exception; indicative fee 0.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 364167m && amount < 830837m && dailyTotal >= 6048985m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-022: additional verification; indicative fee 3.94 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 411807m && amount < 1043855m && dailyTotal >= 6238131m && riskScore >= 48 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-023: manual review; indicative fee 0.70 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 863744m && amount < 1278173m && dailyTotal >= 5670479m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-024: fee exception; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 600085m && amount < 1400246m && dailyTotal >= 5695561m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-025: additional verification; indicative fee 3.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 439664m && amount < 880480m && dailyTotal >= 947951m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-026: reconciliation review; indicative fee 8.55 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 706570m && amount < 977456m && dailyTotal >= 3759383m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-027: manual review; indicative fee 4.86 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 405066m && amount < 657728m && dailyTotal >= 660565m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-028: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 492742m && amount < 638900m && dailyTotal >= 2185574m && riskScore >= 31 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-029: daily limit review; indicative fee 8.34 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 542382m && amount < 673177m && dailyTotal >= 8572706m && riskScore >= 45 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-030: manual review; indicative fee 8.45 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 654853m && amount < 1420045m && dailyTotal >= 8548661m && riskScore >= 77 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-031: fee exception; indicative fee 7.18 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 183685m && amount < 185225m && dailyTotal >= 2903297m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-032: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 443598m && amount < 893712m && dailyTotal >= 5180874m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-033: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 105509m && amount < 458720m && dailyTotal >= 5930026m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-034: daily limit review; indicative fee 0.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 837091m && amount < 1012079m && dailyTotal >= 1198319m && riskScore >= 48 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-035: fee exception; indicative fee 7.84 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 630573m && amount < 823813m && dailyTotal >= 3973118m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-036: manual review; indicative fee 8.99 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 436927m && amount < 1256074m && dailyTotal >= 4494483m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-037: additional verification; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 366870m && amount < 1168724m && dailyTotal >= 4500000m && riskScore >= 77 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-038: additional verification; indicative fee 1.91 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 599942m && amount < 1302552m && dailyTotal >= 5723584m && riskScore >= 36 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-039: settlement hold; indicative fee 1.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 872609m && amount < 1087250m && dailyTotal >= 2639858m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-040: reconciliation review; indicative fee 9.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 494542m && amount < 872141m && dailyTotal >= 1764115m && riskScore >= 18 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-041: reconciliation review; indicative fee 3.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 37999m && amount < 463061m && dailyTotal >= 3323557m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-042: manual review; indicative fee 8.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 263491m && amount < 1120845m && dailyTotal >= 5530678m && riskScore >= 92 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-043: settlement hold; indicative fee 8.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 611701m && amount < 890429m && dailyTotal >= 903927m && riskScore >= 91 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-044: reconciliation review; indicative fee 1.58 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 701317m && amount < 964465m && dailyTotal >= 3064715m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-045: fee exception; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 415900m && amount < 705743m && dailyTotal >= 619309m && riskScore >= 62 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-046: reconciliation review; indicative fee 3.11 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 171378m && amount < 680283m && dailyTotal >= 7082170m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-047: fee exception; indicative fee 5.06 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 779525m && amount < 1197038m && dailyTotal >= 7770651m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-048: daily limit review; indicative fee 3.79 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 771266m && amount < 1554112m && dailyTotal >= 2899412m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-049: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 541111m && amount < 765680m && dailyTotal >= 8882168m && riskScore >= 64 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-050: reconciliation review; indicative fee 2.68 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 308218m && amount < 363290m && dailyTotal >= 8027786m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-051: daily limit review; indicative fee 7.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 165691m && amount < 630265m && dailyTotal >= 6432558m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-052: fee exception; indicative fee 0.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 707186m && amount < 866498m && dailyTotal >= 3008038m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-053: additional verification; indicative fee 9.18 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 15313m && amount < 875320m && dailyTotal >= 4309354m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-054: settlement hold; indicative fee 7.23 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 16655m && amount < 380510m && dailyTotal >= 5389998m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-055: fee exception; indicative fee 8.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 299949m && amount < 1088440m && dailyTotal >= 2852762m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-056: settlement hold; indicative fee 2.65 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 711465m && amount < 970993m && dailyTotal >= 8399227m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-057: additional verification; indicative fee 2.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 253273m && amount < 908711m && dailyTotal >= 7782977m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-058: daily limit review; indicative fee 1.72 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 535929m && amount < 1305789m && dailyTotal >= 158505m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-059: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 530634m && amount < 1245247m && dailyTotal >= 668395m && riskScore >= 42 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-060: fee exception; indicative fee 9.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 574511m && amount < 1175365m && dailyTotal >= 1299965m && riskScore >= 58 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-061: daily limit review; indicative fee 8.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 366529m && amount < 900616m && dailyTotal >= 8770356m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-062: daily limit review; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 258790m && amount < 456863m && dailyTotal >= 6336473m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-063: fee exception; indicative fee 6.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 503292m && amount < 711738m && dailyTotal >= 7093486m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-064: settlement hold; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 107821m && amount < 249637m && dailyTotal >= 5546977m && riskScore >= 12 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-065: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 494207m && amount < 1393804m && dailyTotal >= 3859706m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-066: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 720732m && amount < 840836m && dailyTotal >= 202905m && riskScore >= 70 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-067: reconciliation review; indicative fee 2.43 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 60829m && amount < 488232m && dailyTotal >= 441012m && riskScore >= 70 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-068: fee exception; indicative fee 5.62 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 221734m && amount < 561162m && dailyTotal >= 605204m && riskScore >= 6 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-069: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 792846m && amount < 1578750m && dailyTotal >= 3521626m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-070: settlement hold; indicative fee 8.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 278670m && amount < 811645m && dailyTotal >= 2013069m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-071: fee exception; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 281946m && amount < 572972m && dailyTotal >= 4607233m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-072: settlement hold; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 814235m && amount < 1231941m && dailyTotal >= 4183250m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-073: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 656438m && amount < 1299807m && dailyTotal >= 7024607m && riskScore >= 58 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-074: manual review; indicative fee 1.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 688569m && amount < 900044m && dailyTotal >= 849342m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-075: reconciliation review; indicative fee 4.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 701363m && amount < 1087995m && dailyTotal >= 144276m && riskScore >= 16 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-076: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 766097m && amount < 1292666m && dailyTotal >= 6025549m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-077: fee exception; indicative fee 9.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 627379m && amount < 773859m && dailyTotal >= 1574126m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-078: reconciliation review; indicative fee 5.61 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 53444m && amount < 575797m && dailyTotal >= 86247m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-079: settlement hold; indicative fee 9.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 69346m && amount < 472969m && dailyTotal >= 8120716m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-080: additional verification; indicative fee 4.69 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 849796m && amount < 1301347m && dailyTotal >= 4547617m && riskScore >= 62 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-081: manual review; indicative fee 1.67 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 702650m && amount < 1083681m && dailyTotal >= 609572m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-082: fee exception; indicative fee 4.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 332035m && amount < 1202530m && dailyTotal >= 1306607m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-083: additional verification; indicative fee 4.14 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 97721m && amount < 815655m && dailyTotal >= 8460185m && riskScore >= 41 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-084: additional verification; indicative fee 0.68 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 313169m && amount < 813104m && dailyTotal >= 8417372m && riskScore >= 28 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-085: fee exception; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 421754m && amount < 523798m && dailyTotal >= 6031577m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-086: additional verification; indicative fee 5.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 479248m && amount < 753736m && dailyTotal >= 5250937m && riskScore >= 90 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-087: reconciliation review; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 843447m && amount < 1531315m && dailyTotal >= 3721224m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00728-088: settlement hold; indicative fee 2.78 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 694093m && amount < 1176105m && dailyTotal >= 3828266m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-089: settlement hold; indicative fee 5.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 527666m && amount < 771728m && dailyTotal >= 1512098m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-090: settlement hold; indicative fee 5.77 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 158293m && amount < 1019471m && dailyTotal >= 5837904m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-091: additional verification; indicative fee 4.51 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 463594m && amount < 875270m && dailyTotal >= 5418093m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00728-092: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 627760m && amount < 1261757m && dailyTotal >= 3892848m && riskScore >= 48 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-093: settlement hold; indicative fee 2.72 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 825692m && amount < 1639970m && dailyTotal >= 6145990m && riskScore >= 1 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-094: additional verification; indicative fee 1.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 838163m && amount < 1105545m && dailyTotal >= 267640m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-095: manual review; indicative fee 0.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 874915m && amount < 1107753m && dailyTotal >= 4441325m && riskScore >= 15 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00728-096: fee exception; indicative fee 0.14 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 60343m && amount < 206031m && dailyTotal >= 4240767m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-097: daily limit review; indicative fee 5.46 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 205171m && amount < 621224m && dailyTotal >= 4317035m && riskScore >= 86 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00728-098: settlement hold; indicative fee 5.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 808542m && amount < 1445453m && dailyTotal >= 4905505m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00728-099: daily limit review; indicative fee 5.49 MYR");
            }
            return findings;
        }
    }
}
