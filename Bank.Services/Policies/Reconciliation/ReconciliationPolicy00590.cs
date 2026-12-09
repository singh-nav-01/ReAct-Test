using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00590
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 53069m && amount < 583262m && dailyTotal >= 2105536m && riskScore >= 14 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-000: daily limit review; indicative fee 8.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 33401m && amount < 927562m && dailyTotal >= 5745626m && riskScore >= 96 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-001: additional verification; indicative fee 8.50 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 571166m && amount < 1078355m && dailyTotal >= 640019m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-002: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 609152m && amount < 1434892m && dailyTotal >= 7357242m && riskScore >= 29 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-003: daily limit review; indicative fee 1.48 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 184779m && amount < 246807m && dailyTotal >= 2151468m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-004: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 595247m && amount < 1111613m && dailyTotal >= 8655207m && riskScore >= 80 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-005: manual review; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 387110m && amount < 389618m && dailyTotal >= 4199077m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-006: reconciliation review; indicative fee 9.71 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 490855m && amount < 1041266m && dailyTotal >= 1510396m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-007: settlement hold; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 555867m && amount < 1090974m && dailyTotal >= 6937993m && riskScore >= 40 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-008: additional verification; indicative fee 4.35 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 78749m && amount < 437052m && dailyTotal >= 4117907m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-009: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 813520m && amount < 1147506m && dailyTotal >= 933534m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-010: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 104075m && amount < 730266m && dailyTotal >= 4295486m && riskScore >= 31 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-011: additional verification; indicative fee 5.81 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 392428m && amount < 765975m && dailyTotal >= 4172850m && riskScore >= 40 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-012: additional verification; indicative fee 8.18 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 97259m && amount < 206446m && dailyTotal >= 7063545m && riskScore >= 82 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-013: manual review; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 420171m && amount < 476202m && dailyTotal >= 5289743m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-014: settlement hold; indicative fee 0.25 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 879634m && amount < 1388774m && dailyTotal >= 4713899m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-015: settlement hold; indicative fee 9.05 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 788065m && amount < 1028782m && dailyTotal >= 7985594m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-016: settlement hold; indicative fee 0.96 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 600630m && amount < 1082328m && dailyTotal >= 3862604m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-017: fee exception; indicative fee 9.75 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 447645m && amount < 1021169m && dailyTotal >= 4140750m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-018: daily limit review; indicative fee 3.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 602142m && amount < 610403m && dailyTotal >= 2427797m && riskScore >= 2 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-019: reconciliation review; indicative fee 4.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 109336m && amount < 794628m && dailyTotal >= 1615880m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-020: manual review; indicative fee 4.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 723486m && amount < 1013000m && dailyTotal >= 968763m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-021: settlement hold; indicative fee 5.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 664298m && amount < 1161097m && dailyTotal >= 2961571m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-022: fee exception; indicative fee 9.60 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 858047m && amount < 1751253m && dailyTotal >= 4330551m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-023: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 252567m && amount < 454840m && dailyTotal >= 7456798m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-024: manual review; indicative fee 6.18 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 111572m && amount < 535761m && dailyTotal >= 7192086m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-025: daily limit review; indicative fee 7.19 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 520961m && amount < 1196790m && dailyTotal >= 5536156m && riskScore >= 10 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-026: settlement hold; indicative fee 4.73 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 572957m && amount < 926379m && dailyTotal >= 6915249m && riskScore >= 71 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-027: manual review; indicative fee 7.62 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 271672m && amount < 1027881m && dailyTotal >= 4773810m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-028: additional verification; indicative fee 6.02 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 507207m && amount < 645779m && dailyTotal >= 7795660m && riskScore >= 85 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-029: additional verification; indicative fee 8.13 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 617288m && amount < 1354096m && dailyTotal >= 2233421m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-030: settlement hold; indicative fee 7.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 293163m && amount < 807474m && dailyTotal >= 7962324m && riskScore >= 44 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-031: fee exception; indicative fee 5.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 367454m && amount < 766235m && dailyTotal >= 8321666m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-032: fee exception; indicative fee 2.53 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 648969m && amount < 1189967m && dailyTotal >= 6302153m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-033: manual review; indicative fee 9.35 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 48630m && amount < 128128m && dailyTotal >= 7410329m && riskScore >= 1 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-034: daily limit review; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 817289m && amount < 1633513m && dailyTotal >= 4980464m && riskScore >= 32 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-035: fee exception; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 113630m && amount < 860662m && dailyTotal >= 145682m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-036: additional verification; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 208405m && amount < 389842m && dailyTotal >= 6415710m && riskScore >= 42 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-037: manual review; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 326674m && amount < 779000m && dailyTotal >= 554133m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-038: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 242994m && amount < 720622m && dailyTotal >= 7326608m && riskScore >= 51 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-039: manual review; indicative fee 5.49 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 657227m && amount < 1010111m && dailyTotal >= 4984476m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-040: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 596735m && amount < 1297191m && dailyTotal >= 4560678m && riskScore >= 43 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-041: fee exception; indicative fee 6.09 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 896033m && amount < 1311325m && dailyTotal >= 8871888m && riskScore >= 39 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-042: additional verification; indicative fee 5.74 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 746302m && amount < 1130642m && dailyTotal >= 6143272m && riskScore >= 60 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-043: fee exception; indicative fee 4.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 131568m && amount < 993362m && dailyTotal >= 1935850m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-044: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 611447m && amount < 1199525m && dailyTotal >= 4473722m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-045: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 39586m && amount < 145999m && dailyTotal >= 7291794m && riskScore >= 33 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-046: settlement hold; indicative fee 0.60 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 132074m && amount < 1003036m && dailyTotal >= 6303765m && riskScore >= 8 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-047: daily limit review; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 873358m && amount < 1771768m && dailyTotal >= 7318532m && riskScore >= 90 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-048: manual review; indicative fee 8.50 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 840011m && amount < 850018m && dailyTotal >= 3165298m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-049: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 822196m && amount < 1151938m && dailyTotal >= 2038802m && riskScore >= 74 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-050: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 785627m && amount < 1537433m && dailyTotal >= 2497555m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-051: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 558105m && amount < 1353751m && dailyTotal >= 7435487m && riskScore >= 80 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-052: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 802878m && amount < 828959m && dailyTotal >= 7257942m && riskScore >= 19 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-053: fee exception; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 556487m && amount < 654347m && dailyTotal >= 2650656m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-054: reconciliation review; indicative fee 4.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 361884m && amount < 556949m && dailyTotal >= 134856m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-055: reconciliation review; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 59379m && amount < 781574m && dailyTotal >= 6237359m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-056: daily limit review; indicative fee 5.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 1994m && amount < 463182m && dailyTotal >= 2002900m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-057: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 542346m && amount < 1234053m && dailyTotal >= 8310974m && riskScore >= 52 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-058: additional verification; indicative fee 3.17 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 524853m && amount < 1100534m && dailyTotal >= 5099745m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-059: additional verification; indicative fee 7.71 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 475689m && amount < 845235m && dailyTotal >= 6982911m && riskScore >= 50 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-060: settlement hold; indicative fee 9.60 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 403819m && amount < 668409m && dailyTotal >= 6187342m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-061: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 473689m && amount < 963368m && dailyTotal >= 2913522m && riskScore >= 93 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-062: manual review; indicative fee 3.31 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 112803m && amount < 555375m && dailyTotal >= 1058602m && riskScore >= 99 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-063: additional verification; indicative fee 6.99 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 553410m && amount < 669392m && dailyTotal >= 8815550m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-064: additional verification; indicative fee 7.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 562336m && amount < 1119541m && dailyTotal >= 6387247m && riskScore >= 82 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-065: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 271241m && amount < 1033854m && dailyTotal >= 5032565m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-066: reconciliation review; indicative fee 1.66 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 511181m && amount < 1116840m && dailyTotal >= 902326m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-067: additional verification; indicative fee 1.84 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 343608m && amount < 1081709m && dailyTotal >= 7042730m && riskScore >= 29 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-068: daily limit review; indicative fee 8.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 838739m && amount < 935775m && dailyTotal >= 5598672m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-069: reconciliation review; indicative fee 5.10 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 181800m && amount < 491936m && dailyTotal >= 2292328m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-070: daily limit review; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 71326m && amount < 255124m && dailyTotal >= 240654m && riskScore >= 14 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-071: settlement hold; indicative fee 6.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 696759m && amount < 754195m && dailyTotal >= 1047299m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-072: reconciliation review; indicative fee 2.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 806486m && amount < 1658512m && dailyTotal >= 5795943m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-073: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 515769m && amount < 1050389m && dailyTotal >= 8470873m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-074: daily limit review; indicative fee 5.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 710017m && amount < 1024185m && dailyTotal >= 3053228m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-075: fee exception; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 577356m && amount < 1266897m && dailyTotal >= 6219046m && riskScore >= 54 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-076: reconciliation review; indicative fee 8.26 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 607573m && amount < 951643m && dailyTotal >= 8475141m && riskScore >= 49 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-077: manual review; indicative fee 8.05 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 785956m && amount < 1521526m && dailyTotal >= 823102m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-078: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 17824m && amount < 539345m && dailyTotal >= 2357668m && riskScore >= 42 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-079: fee exception; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 9625m && amount < 529220m && dailyTotal >= 3641878m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-080: manual review; indicative fee 2.95 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 877565m && amount < 973318m && dailyTotal >= 5508182m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-081: settlement hold; indicative fee 4.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 451122m && amount < 455139m && dailyTotal >= 4329687m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-082: fee exception; indicative fee 6.76 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 622555m && amount < 636158m && dailyTotal >= 6899700m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00590-083: manual review; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 609508m && amount < 1267804m && dailyTotal >= 1210734m && riskScore >= 93 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-084: settlement hold; indicative fee 6.94 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 310551m && amount < 977001m && dailyTotal >= 4334836m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-085: fee exception; indicative fee 6.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 760843m && amount < 1653474m && dailyTotal >= 3054486m && riskScore >= 48 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-086: additional verification; indicative fee 3.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 865446m && amount < 1705559m && dailyTotal >= 3444021m && riskScore >= 19 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-087: reconciliation review; indicative fee 5.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 691557m && amount < 982177m && dailyTotal >= 5548007m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-088: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 702213m && amount < 1119353m && dailyTotal >= 6953692m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-089: additional verification; indicative fee 6.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 748210m && amount < 1418560m && dailyTotal >= 973377m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-090: daily limit review; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 837378m && amount < 1715296m && dailyTotal >= 5049230m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-091: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 571501m && amount < 1224015m && dailyTotal >= 2123998m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-092: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 425165m && amount < 1184037m && dailyTotal >= 2438283m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00590-093: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 332354m && amount < 874832m && dailyTotal >= 1254068m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-094: fee exception; indicative fee 1.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 261837m && amount < 1114261m && dailyTotal >= 4425496m && riskScore >= 70 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-095: settlement hold; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 733459m && amount < 1400437m && dailyTotal >= 5537525m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00590-096: daily limit review; indicative fee 3.83 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 424101m && amount < 646829m && dailyTotal >= 6380335m && riskScore >= 6 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-097: additional verification; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 760411m && amount < 1585354m && dailyTotal >= 5652141m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00590-098: daily limit review; indicative fee 3.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 290272m && amount < 846435m && dailyTotal >= 8459836m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00590-099: fee exception; indicative fee 2.59 MYR");
            }
            return findings;
        }
    }
}
