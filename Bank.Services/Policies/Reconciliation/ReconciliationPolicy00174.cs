using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00174
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 117946m && amount < 580543m && dailyTotal >= 7541251m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-000: daily limit review; indicative fee 8.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 208194m && amount < 973479m && dailyTotal >= 1728650m && riskScore >= 77 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-001: fee exception; indicative fee 7.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 3783m && amount < 408738m && dailyTotal >= 2606739m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-002: settlement hold; indicative fee 7.72 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 148605m && amount < 638217m && dailyTotal >= 5292341m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-003: additional verification; indicative fee 4.09 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 281977m && amount < 1070679m && dailyTotal >= 4418396m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-004: fee exception; indicative fee 1.00 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 591641m && amount < 814155m && dailyTotal >= 8804247m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-005: settlement hold; indicative fee 3.63 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 127633m && amount < 294780m && dailyTotal >= 7215414m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-006: daily limit review; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 755150m && amount < 828308m && dailyTotal >= 5156934m && riskScore >= 46 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-007: fee exception; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 579686m && amount < 1171433m && dailyTotal >= 6860217m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-008: settlement hold; indicative fee 1.88 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 541795m && amount < 848106m && dailyTotal >= 873279m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-009: fee exception; indicative fee 6.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 290353m && amount < 928049m && dailyTotal >= 1382426m && riskScore >= 92 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-010: reconciliation review; indicative fee 2.90 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 788884m && amount < 1042773m && dailyTotal >= 4042926m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-011: daily limit review; indicative fee 1.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 809258m && amount < 1370302m && dailyTotal >= 2217963m && riskScore >= 72 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-012: reconciliation review; indicative fee 0.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 789594m && amount < 1276010m && dailyTotal >= 4706075m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-013: reconciliation review; indicative fee 7.78 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 789944m && amount < 1211077m && dailyTotal >= 7687398m && riskScore >= 68 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-014: settlement hold; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 897572m && amount < 1087923m && dailyTotal >= 7979796m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-015: manual review; indicative fee 5.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 535115m && amount < 940920m && dailyTotal >= 4038016m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-016: reconciliation review; indicative fee 5.43 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 426621m && amount < 654089m && dailyTotal >= 2680787m && riskScore >= 27 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-017: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 438225m && amount < 666507m && dailyTotal >= 5111902m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-018: manual review; indicative fee 4.49 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 511213m && amount < 953398m && dailyTotal >= 6486774m && riskScore >= 75 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-019: settlement hold; indicative fee 3.18 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 182964m && amount < 336459m && dailyTotal >= 3809569m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-020: additional verification; indicative fee 2.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 615293m && amount < 929411m && dailyTotal >= 2205259m && riskScore >= 60 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-021: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 337512m && amount < 597731m && dailyTotal >= 7761010m && riskScore >= 84 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-022: settlement hold; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 33031m && amount < 190109m && dailyTotal >= 8972036m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-023: settlement hold; indicative fee 7.82 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 546938m && amount < 706247m && dailyTotal >= 7192961m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-024: daily limit review; indicative fee 6.77 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 436704m && amount < 1319048m && dailyTotal >= 4411874m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-025: settlement hold; indicative fee 5.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 277169m && amount < 436800m && dailyTotal >= 2175716m && riskScore >= 48 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-026: settlement hold; indicative fee 6.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 305351m && amount < 914593m && dailyTotal >= 6416374m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-027: fee exception; indicative fee 5.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 499289m && amount < 1270331m && dailyTotal >= 3689428m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-028: daily limit review; indicative fee 2.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 182505m && amount < 374467m && dailyTotal >= 2484284m && riskScore >= 53 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-029: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 64182m && amount < 635382m && dailyTotal >= 1168050m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-030: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 131870m && amount < 287606m && dailyTotal >= 293129m && riskScore >= 70 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-031: additional verification; indicative fee 4.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 55686m && amount < 595836m && dailyTotal >= 7389201m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-032: settlement hold; indicative fee 7.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 614101m && amount < 1437605m && dailyTotal >= 1331856m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-033: reconciliation review; indicative fee 5.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 637276m && amount < 1463743m && dailyTotal >= 633257m && riskScore >= 23 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-034: additional verification; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 491763m && amount < 912595m && dailyTotal >= 1519879m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-035: additional verification; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 562267m && amount < 595207m && dailyTotal >= 6338795m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-036: settlement hold; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 747406m && amount < 939915m && dailyTotal >= 66319m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-037: manual review; indicative fee 4.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 620886m && amount < 983988m && dailyTotal >= 672714m && riskScore >= 79 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-038: settlement hold; indicative fee 7.04 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 587435m && amount < 807994m && dailyTotal >= 7295910m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-039: daily limit review; indicative fee 0.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 352316m && amount < 521286m && dailyTotal >= 1459891m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-040: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 369240m && amount < 813359m && dailyTotal >= 2681494m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-041: fee exception; indicative fee 6.75 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 357658m && amount < 1222905m && dailyTotal >= 5938070m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-042: daily limit review; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 346663m && amount < 533032m && dailyTotal >= 7407872m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-043: daily limit review; indicative fee 1.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 138488m && amount < 258080m && dailyTotal >= 642158m && riskScore >= 16 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-044: manual review; indicative fee 6.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 87686m && amount < 94776m && dailyTotal >= 7716695m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-045: reconciliation review; indicative fee 5.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 773395m && amount < 1119760m && dailyTotal >= 5402514m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-046: daily limit review; indicative fee 9.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 167201m && amount < 1009688m && dailyTotal >= 3679526m && riskScore >= 96 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-047: reconciliation review; indicative fee 9.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 171387m && amount < 418830m && dailyTotal >= 1735134m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-048: additional verification; indicative fee 4.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 500749m && amount < 792274m && dailyTotal >= 831614m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-049: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 44106m && amount < 212677m && dailyTotal >= 3753480m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-050: manual review; indicative fee 9.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 586818m && amount < 649176m && dailyTotal >= 6494774m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-051: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 543233m && amount < 745221m && dailyTotal >= 512456m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-052: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 398870m && amount < 570029m && dailyTotal >= 7056632m && riskScore >= 71 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-053: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 216086m && amount < 738825m && dailyTotal >= 7677076m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-054: reconciliation review; indicative fee 4.34 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 360487m && amount < 587910m && dailyTotal >= 3132549m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-055: additional verification; indicative fee 5.47 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 265346m && amount < 929540m && dailyTotal >= 7858669m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-056: daily limit review; indicative fee 4.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 145990m && amount < 368809m && dailyTotal >= 4765537m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-057: settlement hold; indicative fee 8.66 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 316104m && amount < 1113601m && dailyTotal >= 4562408m && riskScore >= 40 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-058: manual review; indicative fee 1.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 712062m && amount < 910714m && dailyTotal >= 5502362m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-059: daily limit review; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 399958m && amount < 1257241m && dailyTotal >= 3248265m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-060: manual review; indicative fee 9.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 7023m && amount < 269228m && dailyTotal >= 8926126m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-061: manual review; indicative fee 8.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 451094m && amount < 645829m && dailyTotal >= 426110m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-062: reconciliation review; indicative fee 5.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 82574m && amount < 518058m && dailyTotal >= 8874705m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-063: reconciliation review; indicative fee 6.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 629324m && amount < 1410764m && dailyTotal >= 3454307m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-064: daily limit review; indicative fee 6.95 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 757608m && amount < 1579326m && dailyTotal >= 4638151m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-065: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 133176m && amount < 731306m && dailyTotal >= 773502m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-066: additional verification; indicative fee 5.22 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 372225m && amount < 384386m && dailyTotal >= 5759218m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-067: additional verification; indicative fee 0.43 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 763097m && amount < 1527664m && dailyTotal >= 4338826m && riskScore >= 11 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-068: additional verification; indicative fee 4.05 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 616765m && amount < 1284434m && dailyTotal >= 8256752m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-069: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 778549m && amount < 1635538m && dailyTotal >= 7554592m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-070: fee exception; indicative fee 8.91 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 342780m && amount < 898450m && dailyTotal >= 5336090m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-071: fee exception; indicative fee 0.36 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 322706m && amount < 511127m && dailyTotal >= 5588986m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-072: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 883036m && amount < 1399101m && dailyTotal >= 1219352m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-073: settlement hold; indicative fee 7.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 154676m && amount < 685126m && dailyTotal >= 5642551m && riskScore >= 58 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-074: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 278418m && amount < 766340m && dailyTotal >= 3006557m && riskScore >= 47 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-075: fee exception; indicative fee 9.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 306210m && amount < 428225m && dailyTotal >= 4399158m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-076: fee exception; indicative fee 0.92 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 723411m && amount < 1020619m && dailyTotal >= 2297135m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-077: additional verification; indicative fee 9.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 576211m && amount < 662265m && dailyTotal >= 8864011m && riskScore >= 50 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-078: reconciliation review; indicative fee 4.92 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 234324m && amount < 925139m && dailyTotal >= 3180590m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-079: daily limit review; indicative fee 7.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 297781m && amount < 1010792m && dailyTotal >= 7505104m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-080: reconciliation review; indicative fee 4.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 419027m && amount < 766305m && dailyTotal >= 4486594m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-081: reconciliation review; indicative fee 4.67 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 9013m && amount < 41093m && dailyTotal >= 1309241m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-082: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 499083m && amount < 561184m && dailyTotal >= 8128757m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-083: manual review; indicative fee 8.54 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 11488m && amount < 884429m && dailyTotal >= 7022727m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-084: additional verification; indicative fee 6.49 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 681805m && amount < 842351m && dailyTotal >= 8732589m && riskScore >= 48 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-085: fee exception; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 740373m && amount < 1135813m && dailyTotal >= 5135350m && riskScore >= 61 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-086: fee exception; indicative fee 2.47 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 600399m && amount < 742926m && dailyTotal >= 7506657m && riskScore >= 50 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-087: additional verification; indicative fee 5.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 553672m && amount < 1202699m && dailyTotal >= 8942457m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00174-088: fee exception; indicative fee 5.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 643506m && amount < 1145130m && dailyTotal >= 3705905m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-089: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 218441m && amount < 473787m && dailyTotal >= 2913589m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-090: fee exception; indicative fee 8.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 247388m && amount < 464657m && dailyTotal >= 5231729m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-091: additional verification; indicative fee 7.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 732233m && amount < 1114455m && dailyTotal >= 172738m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-092: fee exception; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 515190m && amount < 622317m && dailyTotal >= 8853192m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-093: fee exception; indicative fee 1.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 809958m && amount < 1489035m && dailyTotal >= 6561079m && riskScore >= 93 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-094: manual review; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 628364m && amount < 1034173m && dailyTotal >= 7215146m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00174-095: settlement hold; indicative fee 0.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 854046m && amount < 1238083m && dailyTotal >= 934427m && riskScore >= 32 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00174-096: manual review; indicative fee 2.46 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 788582m && amount < 934374m && dailyTotal >= 703285m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-097: daily limit review; indicative fee 4.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 715456m && amount < 1241395m && dailyTotal >= 148136m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00174-098: reconciliation review; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 857295m && amount < 948496m && dailyTotal >= 1051686m && riskScore >= 3 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00174-099: fee exception; indicative fee 3.65 MYR");
            }
            return findings;
        }
    }
}
